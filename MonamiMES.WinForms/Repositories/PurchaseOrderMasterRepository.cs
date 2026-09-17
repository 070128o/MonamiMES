using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using MonamiMes.WinForms.Models;

namespace MonamiMes.WinForms.Repositories
{
    /// <summary>
    /// PurchaseOrderMaster 테이블에 대한 순수 CRUD 로직을 담당하는 Repository 클래스
    /// </summary>
    public class PurchaseOrderMasterRepository
    {
        /// <summary>
        /// 구매발주 전체 목록을 최신순으로 조회합니다. ItemMaster와 JOIN하여 품목코드/품목명도 함께 조회
        /// </summary>
        public List<PurchaseOrderMasterDto> GetAll()
        {
            var resultList = new List<PurchaseOrderMasterDto>();

            const string query = @"
                SELECT p.PoId, p.PoNo, p.ItemId, p.OrderQty, p.PoStatus, p.ExpectedDate, p.CreatedDate,
                       i.ItemCode, i.ItemName
                FROM dbo.PurchaseOrderMaster p
                INNER JOIN dbo.ItemMaster i ON p.ItemId = i.ItemId
                ORDER BY p.PoId DESC;";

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
                    throw new Exception("구매발주 목록 조회 중 오류가 발생했습니다.", ex);
                }
            }

            return resultList;
        }

        /// <summary>
        /// 새로운 구매발주를 등록합니다. 초기 상태는 항상 'WAIT'(대기)로 등록됩니다.
        /// </summary>
        public void Insert(PurchaseOrderMasterDto po)
        {
            const string query = @"
                INSERT INTO dbo.PurchaseOrderMaster (PoNo, ItemId, OrderQty, PoStatus, ExpectedDate)
                VALUES (@PoNo, @ItemId, @OrderQty, @PoStatus, @ExpectedDate);";

            using (var connection = new SqlConnection(DbConfig.ConnectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@PoNo", po.PoNo);
                command.Parameters.AddWithValue("@ItemId", po.ItemId);
                command.Parameters.AddWithValue("@OrderQty", po.OrderQty);
                command.Parameters.AddWithValue("@PoStatus", po.PoStatus);
                command.Parameters.AddWithValue("@ExpectedDate", po.ExpectedDate);

                try
                {
                    connection.Open();
                    command.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    throw new Exception("구매발주 등록 중 오류가 발생했습니다.", ex);
                }
            }
        }

        public bool ExistsByPoNo(string poNo)
        {
            const string query = @"
                SELECT COUNT(1)
                FROM dbo.PurchaseOrderMaster
                WHERE PoNo = @PoNo;";

            using (var connection = new SqlConnection(DbConfig.ConnectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@PoNo", poNo);

                try
                {
                    connection.Open();
                    int count = (int)command.ExecuteScalar();
                    return count > 0;
                }
                catch (SqlException ex)
                {
                    throw new Exception("발주번호 중복 확인 중 오류가 발생했습니다.", ex);
                }
            }
        }

        /// <summary>
        /// 발주 등록 화면의 품목 선택 콤보박스를 채우기 위해, 원자재(RAW)만 조회합니다.
        /// (구매 대상은 원자재이지, 우리가 직접 만드는 반제품/완제품이 아니므로)
        /// </summary>
        public List<ItemMasterDto> GetRawItemList()
        {
            var resultList = new List<ItemMasterDto>();

            const string query = @"
                SELECT ItemId, ItemCode, ItemName, ItemType, Unit, SafetyStock, UseYn, CreatedDate
                FROM dbo.ItemMaster
                WHERE UseYn = 'Y' AND ItemType = 'RAW'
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
                    throw new Exception("원자재 목록 조회 중 오류가 발생했습니다.", ex);
                }
            }

            return resultList;
        }
    }
}