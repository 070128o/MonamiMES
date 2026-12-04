using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using MonamiMes.WinForms.Models;

namespace MonamiMes.WinForms.Repositories
{
    /// <summary>
    /// SalesOrderMaster 테이블에 대한 순수 CRUD 로직을 담당하는 Repository 클래스
    /// </summary>
    public class SalesOrderMasterRepository
    {
        public List<SalesOrderMasterDto> GetAll()
        {
            var resultList = new List<SalesOrderMasterDto>();

            const string query = @"
                SELECT s.SoId, s.SoNo, s.ItemId, s.OrderQty, s.SoStatus, s.DueDate, s.CreatedDate,
                       i.ItemCode, i.ItemName
                FROM dbo.SalesOrderMaster s
                INNER JOIN dbo.ItemMaster i ON s.ItemId = i.ItemId
                ORDER BY s.SoId DESC;";

            using (var connection = new SqlConnection(DbConfig.ConnectionString))
            using (var command = new SqlCommand(query, connection))
            {
                try
                {
                    connection.Open();

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            resultList.Add(new SalesOrderMasterDto
                            {
                                SoId = reader.GetInt32(reader.GetOrdinal("SoId")),
                                SoNo = reader.GetString(reader.GetOrdinal("SoNo")),
                                ItemId = reader.GetInt32(reader.GetOrdinal("ItemId")),
                                OrderQty = reader.GetInt32(reader.GetOrdinal("OrderQty")),
                                SoStatus = reader.GetString(reader.GetOrdinal("SoStatus")),
                                DueDate = reader.GetDateTime(reader.GetOrdinal("DueDate")),
                                CreatedDate = reader.GetDateTime(reader.GetOrdinal("CreatedDate")),
                                ItemCode = reader.GetString(reader.GetOrdinal("ItemCode")),
                                ItemName = reader.GetString(reader.GetOrdinal("ItemName"))
                            });
                        }
                    }
                }
                catch (SqlException ex)
                {
                    throw new Exception("영업수주 목록 조회 중 오류가 발생했습니다.", ex);
                }
            }

            return resultList;
        }

        /// <summary>
        /// 수주번호 채번, 수주 등록, 공정별 작업지시 생성을 하나의 트랜잭션으로 처리합니다.
        /// </summary>
        public (string SoNo, int WorkOrderCount) InsertWithWorkOrders(SalesOrderMasterDto so)
        {
            return DbTransactionRunner.Run("영업수주 등록 중 오류가 발생하여 전체 처리가 취소되었습니다.",
                (connection, transaction) =>
            {
                // 1. 수주번호 채번 ex) 20261204-001
                string prefix = $"{DateTime.Today:yyyyMMdd}-";
                int next = (int)DbTransactionRunner.Scalar(connection, transaction, @"
                    SELECT ISNULL(MAX(CAST(RIGHT(SoNo, 3) AS INT)), 0)
                    FROM dbo.SalesOrderMaster WITH (UPDLOCK, HOLDLOCK)
                    WHERE SoNo LIKE @Prefix + '[0-9][0-9][0-9]';", ("@Prefix", prefix))! + 1;

                if (next > 999)
                {
                    throw new ArgumentException("오늘 등록할 수 있는 수주번호(999건)를 모두 사용했습니다.");
                }

                string soNo = $"{prefix}{next:D3}";

                // 2. 수주 등록
                int soId = (int)DbTransactionRunner.Scalar(connection, transaction, @"
                    INSERT INTO dbo.SalesOrderMaster (SoNo, ItemId, OrderQty, SoStatus, DueDate)
                    OUTPUT INSERTED.SoId
                    VALUES (@SoNo, @ItemId, @OrderQty, 'WAIT', @DueDate);",
                    ("@SoNo", soNo), ("@ItemId", so.ItemId), ("@OrderQty", so.OrderQty), ("@DueDate", so.DueDate))!;

                // 3. 공정순서 조회
                var steps = new List<(int Seq, int ProcessId, string Type, string UseYn)>();
                using (var command = DbTransactionRunner.Command(connection, transaction, @"
                    SELECT r.ProcessSeq, r.ProcessId, p.ProcessType, p.UseYn
                    FROM dbo.ItemRouting r
                    INNER JOIN dbo.ProcessMaster p ON r.ProcessId = p.ProcessId
                    WHERE r.ItemId = @ItemId AND r.UseYn = 'Y'
                    ORDER BY r.ProcessSeq;", ("@ItemId", so.ItemId)))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        steps.Add((reader.GetInt32(0), reader.GetInt32(1), reader.GetString(2), reader.GetString(3)));
                    }
                }

                if (steps.Count == 0)
                {
                    throw new ArgumentException("선택한 품목의 공정순서가 없습니다. [품목별 공정순서]에서 먼저 등록해주세요.");
                }

                if (steps.Exists(step => step.UseYn != "Y") || steps[steps.Count - 1].Type != "ASSEMBLY")
                {
                    throw new ArgumentException("공정순서를 확인해주세요. (사용 중인 공정, 최종공정은 조립/검사)");
                }

                // 4. 공정별 작업지시 생성
                foreach (var step in steps)
                {
                    DbTransactionRunner.Execute(connection, transaction, @"
                        INSERT INTO dbo.WorkOrderMaster
                            (WorkOrderNo, ItemId, OrderQty, OrderStatus, DueDate, SoId, ProcessId, ProcessSeq)
                        VALUES
                            (@WorkOrderNo, @ItemId, @OrderQty, 'WAIT', @DueDate, @SoId, @ProcessId, @ProcessSeq);",
                        ("@WorkOrderNo", $"WO-{soNo}-{step.Seq:D3}"), ("@ItemId", so.ItemId),
                        ("@OrderQty", so.OrderQty), ("@DueDate", so.DueDate), ("@SoId", soId),
                        ("@ProcessId", step.ProcessId), ("@ProcessSeq", step.Seq));
                }

                return (soNo, steps.Count);
            });
        }

        /// <summary>
        /// 수주 등록 화면의 품목 선택 콤보박스를 채우기 위해, 완제품(FINISHED)만 조회합니다.
        /// (고객이 주문하는 대상은 완제품이므로)
        /// </summary>
        public List<ItemMasterDto> GetFinishedItemList()
        {
            var resultList = new List<ItemMasterDto>();

            const string query = @"
                SELECT ItemId, ItemCode, ItemName, ItemType, Unit, SafetyStock, UseYn, CreatedDate
                FROM dbo.ItemMaster
                WHERE UseYn = 'Y' AND ItemType = 'FINISHED'
                ORDER BY ItemCode;";

            using (var connection = new SqlConnection(DbConfig.ConnectionString))
            using (var command = new SqlCommand(query, connection))
            {
                try
                {
                    connection.Open();

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            resultList.Add(new ItemMasterDto
                            {
                                ItemId = reader.GetInt32(reader.GetOrdinal("ItemId")),
                                ItemCode = reader.GetString(reader.GetOrdinal("ItemCode")),
                                ItemName = reader.GetString(reader.GetOrdinal("ItemName")),
                                ItemType = reader.GetString(reader.GetOrdinal("ItemType")),
                                Unit = reader.GetString(reader.GetOrdinal("Unit")),
                                SafetyStock = reader.GetInt32(reader.GetOrdinal("SafetyStock")),
                                UseYn = reader.GetString(reader.GetOrdinal("UseYn")),
                                CreatedDate = reader.GetDateTime(reader.GetOrdinal("CreatedDate"))
                            });
                        }
                    }
                }
                catch (SqlException ex)
                {
                    throw new Exception("완제품 목록 조회 중 오류가 발생했습니다.", ex);
                }
            }

            return resultList;
        }
    }
}
