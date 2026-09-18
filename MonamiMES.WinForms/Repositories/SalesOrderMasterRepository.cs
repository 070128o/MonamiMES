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

        public void Insert(SalesOrderMasterDto so)
        {
            const string query = @"
                INSERT INTO dbo.SalesOrderMaster (SoNo, ItemId, OrderQty, SoStatus, DueDate)
                VALUES (@SoNo, @ItemId, @OrderQty, @SoStatus, @DueDate);";

            using (var connection = new SqlConnection(DbConfig.ConnectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@SoNo", so.SoNo);
                command.Parameters.AddWithValue("@ItemId", so.ItemId);
                command.Parameters.AddWithValue("@OrderQty", so.OrderQty);
                command.Parameters.AddWithValue("@SoStatus", so.SoStatus);
                command.Parameters.AddWithValue("@DueDate", so.DueDate);

                try
                {
                    connection.Open();
                    command.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    throw new Exception("영업수주 등록 중 오류가 발생했습니다.", ex);
                }
            }
        }

        public bool ExistsBySoNo(string soNo)
        {
            const string query = @"
                SELECT COUNT(1)
                FROM dbo.SalesOrderMaster
                WHERE SoNo = @SoNo;";

            using (var connection = new SqlConnection(DbConfig.ConnectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@SoNo", soNo);

                try
                {
                    connection.Open();
                    int count = (int)command.ExecuteScalar();
                    return count > 0;
                }
                catch (SqlException ex)
                {
                    throw new Exception("수주번호 중복 확인 중 오류가 발생했습니다.", ex);
                }
            }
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