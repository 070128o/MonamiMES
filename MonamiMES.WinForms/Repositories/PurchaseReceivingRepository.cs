using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using MonamiMes.WinForms.Models;

namespace MonamiMes.WinForms.Repositories
{
    /// <summary>
    /// PurchaseReceiving 테이블에 대한 CRUD 로직을 담당하는 Repository 클래스
    /// 입고 등록과 발주상태 변경을 하나의 트랜잭션으로 함께 처리
    /// </summary>
    public class PurchaseReceivingRepository
    {
        /// <summary>
        /// 입고 전체 목록을 최신순으로 조회합니다.
        /// PurchaseOrderMaster, ItemMaster와 JOIN하여 발주번호/품목정보도 함께 조회합니다.
        /// </summary>
        public List<PurchaseReceivingDto> GetAll()
        {
            var resultList = new List<PurchaseReceivingDto>();

            const string query = @"
                SELECT r.ReceivingId, r.PoId, r.ReceivedQty, r.ReceivedDate,
                       p.PoNo, p.OrderQty, i.ItemCode, i.ItemName
                FROM dbo.PurchaseReceiving r
                INNER JOIN dbo.PurchaseOrderMaster p ON r.PoId = p.PoId
                INNER JOIN dbo.ItemMaster i ON p.ItemId = i.ItemId
                ORDER BY r.ReceivingId DESC;";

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
                            resultList.Add(new PurchaseReceivingDto
                            {
                                ReceivingId = reader.GetInt32(reader.GetOrdinal("ReceivingId")),
                                PoId = reader.GetInt32(reader.GetOrdinal("PoId")),
                                ReceivedQty = reader.GetInt32(reader.GetOrdinal("ReceivedQty")),
                                ReceivedDate = reader.GetDateTime(reader.GetOrdinal("ReceivedDate")),
                                PoNo = reader.GetString(reader.GetOrdinal("PoNo")),
                                OrderQty = reader.GetInt32(reader.GetOrdinal("OrderQty")),
                                ItemCode = reader.GetString(reader.GetOrdinal("ItemCode")),
                                ItemName = reader.GetString(reader.GetOrdinal("ItemName"))
                            });
                        }
                    }
                }
                catch (SqlException ex)
                {
                    throw new Exception("구매입고 목록 조회 중 오류가 발생했습니다.", ex);
                }
            }

            return resultList;
        }

        /// <summary>
        /// 입고를 등록하고, 동시에 대상 발주의 상태를 'RECEIVED'로 변경합니다.
        /// 두 작업을 하나의 트랜잭션으로 묶어, 하나라도 실패하면 전체를 취소(Rollback)합니다.
        /// </summary>
        public void RegisterReceiving(PurchaseReceivingDto receiving)
        {
            using (var connection = new SqlConnection(DbConfig.ConnectionString))
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        const string insertQuery = @"
                            INSERT INTO dbo.PurchaseReceiving (PoId, ReceivedQty)
                            VALUES (@PoId, @ReceivedQty);";

                        using (var insertCommand = new SqlCommand(insertQuery, connection, transaction))
                        {
                            insertCommand.Parameters.AddWithValue("@PoId", receiving.PoId);
                            insertCommand.Parameters.AddWithValue("@ReceivedQty", receiving.ReceivedQty);
                            insertCommand.ExecuteNonQuery();
                        }

                        const string updateQuery = @"
                            UPDATE dbo.PurchaseOrderMaster
                            SET PoStatus = 'RECEIVED'
                            WHERE PoId = @PoId;";

                        using (var updateCommand = new SqlCommand(updateQuery, connection, transaction))
                        {
                            updateCommand.Parameters.AddWithValue("@PoId", receiving.PoId);
                            updateCommand.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        throw new Exception("구매입고 등록 중 오류가 발생하여 전체 처리가 취소되었습니다.", ex);
                    }
                }
            }
        }

        /// <summary>
        /// 입고 등록 화면의 발주 선택 콤보박스를 채우기 위해, 대기(WAIT) 상태인 발주만 조회합니다.
        /// (이미 입고 완료되었거나 취소된 발주는 입고 대상이 아니므로)
        /// </summary>
        public List<PurchaseOrderMasterDto> GetWaitingPoList()
        {
            var resultList = new List<PurchaseOrderMasterDto>();

            const string query = @"
                SELECT p.PoId, p.PoNo, p.ItemId, p.OrderQty, p.PoStatus, p.ExpectedDate, p.CreatedDate,
                       i.ItemCode, i.ItemName
                FROM dbo.PurchaseOrderMaster p
                INNER JOIN dbo.ItemMaster i ON p.ItemId = i.ItemId
                WHERE p.PoStatus = 'WAIT'
                ORDER BY p.PoNo;";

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
                            resultList.Add(new PurchaseOrderMasterDto
                            {
                                PoId = reader.GetInt32(reader.GetOrdinal("PoId")),
                                PoNo = reader.GetString(reader.GetOrdinal("PoNo")),
                                ItemId = reader.GetInt32(reader.GetOrdinal("ItemId")),
                                OrderQty = reader.GetInt32(reader.GetOrdinal("OrderQty")),
                                PoStatus = reader.GetString(reader.GetOrdinal("PoStatus")),
                                ExpectedDate = reader.GetDateTime(reader.GetOrdinal("ExpectedDate")),
                                CreatedDate = reader.GetDateTime(reader.GetOrdinal("CreatedDate")),
                                ItemCode = reader.GetString(reader.GetOrdinal("ItemCode")),
                                ItemName = reader.GetString(reader.GetOrdinal("ItemName"))
                            });
                        }
                    }
                }
                catch (SqlException ex)
                {
                    throw new Exception("대기중인 발주 목록 조회 중 오류가 발생했습니다.", ex);
                }
            }

            return resultList;
        }
    }
}