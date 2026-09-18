using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using MonamiMes.WinForms.Models;

namespace MonamiMes.WinForms.Repositories
{
    /// <summary>
    /// SalesShipping 테이블에 대한 CRUD 로직을 담당하는 Repository 클래스
    /// 출하 등록과 수주상태 변경을 하나의 트랜잭션으로 함께 처리
    /// </summary>
    public class SalesShippingRepository
    {
        public List<SalesShippingDto> GetAll()
        {
            var resultList = new List<SalesShippingDto>();

            const string query = @"
                SELECT sh.ShippingId, sh.SoId, sh.ShippedQty, sh.ShippedDate,
                       so.SoNo, so.OrderQty, i.ItemCode, i.ItemName
                FROM dbo.SalesShipping sh
                INNER JOIN dbo.SalesOrderMaster so ON sh.SoId = so.SoId
                INNER JOIN dbo.ItemMaster i ON so.ItemId = i.ItemId
                ORDER BY sh.ShippingId DESC;";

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
                            resultList.Add(new SalesShippingDto
                            {
                                ShippingId = reader.GetInt32(reader.GetOrdinal("ShippingId")),
                                SoId = reader.GetInt32(reader.GetOrdinal("SoId")),
                                ShippedQty = reader.GetInt32(reader.GetOrdinal("ShippedQty")),
                                ShippedDate = reader.GetDateTime(reader.GetOrdinal("ShippedDate")),
                                SoNo = reader.GetString(reader.GetOrdinal("SoNo")),
                                OrderQty = reader.GetInt32(reader.GetOrdinal("OrderQty")),
                                ItemCode = reader.GetString(reader.GetOrdinal("ItemCode")),
                                ItemName = reader.GetString(reader.GetOrdinal("ItemName"))
                            });
                        }
                    }
                }
                catch (SqlException ex)
                {
                    throw new Exception("영업출하 목록 조회 중 오류가 발생했습니다.", ex);
                }
            }

            return resultList;
        }

        /// <summary>
        /// 출하를 등록하고, 동시에 대상 수주의 상태를 'SHIPPED'로 변경합니다.
        /// 두 작업을 하나의 트랜잭션으로 묶어, 하나라도 실패하면 전체를 취소(Rollback)합니다.
        /// </summary>
        public void RegisterShipping(SalesShippingDto shipping)
        {
            using (var connection = new SqlConnection(DbConfig.ConnectionString))
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        const string insertQuery = @"
                            INSERT INTO dbo.SalesShipping (SoId, ShippedQty)
                            VALUES (@SoId, @ShippedQty);";

                        using (var insertCommand = new SqlCommand(insertQuery, connection, transaction))
                        {
                            insertCommand.Parameters.AddWithValue("@SoId", shipping.SoId);
                            insertCommand.Parameters.AddWithValue("@ShippedQty", shipping.ShippedQty);
                            insertCommand.ExecuteNonQuery();
                        }

                        const string updateQuery = @"
                            UPDATE dbo.SalesOrderMaster
                            SET SoStatus = 'SHIPPED'
                            WHERE SoId = @SoId;";

                        using (var updateCommand = new SqlCommand(updateQuery, connection, transaction))
                        {
                            updateCommand.Parameters.AddWithValue("@SoId", shipping.SoId);
                            updateCommand.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        throw new Exception("영업출하 등록 중 오류가 발생하여 전체 처리가 취소되었습니다.", ex);
                    }
                }
            }
        }

        /// <summary>
        /// 출하 등록 화면의 수주 선택 콤보박스를 채우기 위해, 대기(WAIT) 상태인 수주만 조회합니다.
        /// </summary>
        public List<SalesOrderMasterDto> GetWaitingSoList()
        {
            var resultList = new List<SalesOrderMasterDto>();

            const string query = @"
                SELECT s.SoId, s.SoNo, s.ItemId, s.OrderQty, s.SoStatus, s.DueDate, s.CreatedDate,
                       i.ItemCode, i.ItemName
                FROM dbo.SalesOrderMaster s
                INNER JOIN dbo.ItemMaster i ON s.ItemId = i.ItemId
                WHERE s.SoStatus = 'WAIT'
                ORDER BY s.SoNo;";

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
                    throw new Exception("대기중인 수주 목록 조회 중 오류가 발생했습니다.", ex);
                }
            }

            return resultList;
        }
    }
}