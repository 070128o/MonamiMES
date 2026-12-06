using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using MonamiMes.WinForms.Models;

namespace MonamiMes.WinForms.Repositories
{
    /// <summary>
    /// ItemBOM 테이블에 대한 순수 CRUD(ADO.NET 기반) 로직을 담당하는 Repository 클래스
    /// 같은 ItemMaster 테이블을 부모/자식 두 가지 역할로 각각 JOIN하여 조회
    /// </summary>
    public class ItemBOMRepository
    {
        /// <summary>
        /// 사용 여부(UseYn='Y')인 BOM 전체 목록을 조회합니다.
        /// ItemMaster 테이블을 부모(pi)와 자식(ci) 두 번 JOIN하여
        /// 상위/구성 품목의 코드와 이름을 함께 조회합니다.
        /// </summary>
        public List<ItemBOMDto> GetAll()
        {
            var resultList = new List<ItemBOMDto>();

            const string query = @"
                SELECT b.BomId, b.ParentItemId, b.ChildItemId, b.RequiredQty, b.UseYn, b.CreatedDate,
                       pi.ItemCode AS ParentItemCode, pi.ItemName AS ParentItemName,
                       ci.ItemCode AS ChildItemCode, ci.ItemName AS ChildItemName
                FROM dbo.ItemBOM b
                INNER JOIN dbo.ItemMaster pi ON b.ParentItemId = pi.ItemId
                INNER JOIN dbo.ItemMaster ci ON b.ChildItemId = ci.ItemId
                WHERE b.UseYn = 'Y'
                ORDER BY b.BomId DESC;";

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
                            resultList.Add(new ItemBOMDto
                            {
                                BomId = reader.GetInt32(reader.GetOrdinal("BomId")),
                                ParentItemId = reader.GetInt32(reader.GetOrdinal("ParentItemId")),
                                ChildItemId = reader.GetInt32(reader.GetOrdinal("ChildItemId")),
                                RequiredQty = reader.GetDecimal(reader.GetOrdinal("RequiredQty")),
                                UseYn = reader.GetString(reader.GetOrdinal("UseYn")),
                                CreatedDate = reader.GetDateTime(reader.GetOrdinal("CreatedDate")),
                                ParentItemCode = reader.GetString(reader.GetOrdinal("ParentItemCode")),
                                ParentItemName = reader.GetString(reader.GetOrdinal("ParentItemName")),
                                ChildItemCode = reader.GetString(reader.GetOrdinal("ChildItemCode")),
                                ChildItemName = reader.GetString(reader.GetOrdinal("ChildItemName"))
                            });
                        }
                    }
                }
                catch (SqlException ex)
                {
                    throw new Exception("BOM 목록 조회 중 오류가 발생했습니다.", ex);
                }
            }

            return resultList;
        }

        /// <summary>
        /// 새로운 BOM 항목을 등록합니다. Parameterized Query를 사용하여 SQL Injection을 방지합니다.
        /// </summary>
        public void Insert(ItemBOMDto bom)
        {
            const string query = @"
                INSERT INTO dbo.ItemBOM (ParentItemId, ChildItemId, RequiredQty, UseYn)
                VALUES (@ParentItemId, @ChildItemId, @RequiredQty, @UseYn);";

            using (var connection = new SqlConnection(DbConfig.ConnectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@ParentItemId", bom.ParentItemId);
                command.Parameters.AddWithValue("@ChildItemId", bom.ChildItemId);
                command.Parameters.AddWithValue("@RequiredQty", bom.RequiredQty);
                command.Parameters.AddWithValue("@UseYn", bom.UseYn);

                try
                {
                    connection.Open();
                    command.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    throw new Exception("BOM 등록 중 오류가 발생했습니다.", ex);
                }
            }
        }

        /// <summary>
        /// 같은 상위품목+구성품목 조합이 이미 존재하는지 확인합니다. (중복 등록 방지용)
        /// </summary>
        public bool ExistsByParentAndChild(int parentItemId, int childItemId)
        {
            const string query = @"
                SELECT COUNT(1)
                FROM dbo.ItemBOM
                WHERE ParentItemId = @ParentItemId AND ChildItemId = @ChildItemId;";

            using (var connection = new SqlConnection(DbConfig.ConnectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@ParentItemId", parentItemId);
                command.Parameters.AddWithValue("@ChildItemId", childItemId);

                try
                {
                    connection.Open();
                    int count = (int)command.ExecuteScalar();
                    return count > 0;
                }
                catch (SqlException ex)
                {
                    throw new Exception("BOM 중복 확인 중 오류가 발생했습니다.", ex);
                }
            }
        }

        /// <summary>
        /// 구성품목 선택 콤보박스를 채우기 위해,
        /// 사용 중인 품목 전체 목록을 조회합니다.
        /// </summary>
        public List<ItemMasterDto> GetActiveItemList()
        {
            var resultList = new List<ItemMasterDto>();

            const string query = @"
                SELECT ItemId, ItemCode, ItemName, ItemType, Unit, SafetyStock, UseYn, CreatedDate
                FROM dbo.ItemMaster
                WHERE UseYn = 'Y'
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
                    throw new Exception("품목 목록 조회 중 오류가 발생했습니다.", ex);
                }
            }

            return resultList;
        }

        /// <summary>
        /// 상위품목 콤보박스용: 사용 중인 완제품만 조회합니다.
        /// </summary>
        public List<ItemMasterDto> GetFinishedItemList()
        {
            var resultList = new List<ItemMasterDto>();

            const string query = @"
                SELECT ItemId, ItemCode, ItemName, ItemType, Unit, SafetyStock, UseYn, CreatedDate
                FROM dbo.ItemMaster
                WHERE UseYn = 'Y' AND ItemType = @ItemType
                ORDER BY ItemCode;";

            using (var connection = new SqlConnection(DbConfig.ConnectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@ItemType", ItemTypeCode.Finished);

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

        /// <summary>
        /// 기존 BOM의 수정 가능 항목을 UPDATE 합니다. 식별 코드는 변경하지 않습니다.
        /// </summary>
        /// <exception cref="ArgumentException">수정 대상이 존재하지 않는 경우</exception>
        public void Update(ItemBOMDto bom)
        {
            const string query = @"
                UPDATE dbo.ItemBOM
                SET RequiredQty = @RequiredQty,
                    UseYn = @UseYn
                WHERE BomId = @BomId;";

            using (var connection = new SqlConnection(DbConfig.ConnectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@BomId", bom.BomId);
                command.Parameters.AddWithValue("@RequiredQty", bom.RequiredQty);
                command.Parameters.AddWithValue("@UseYn", bom.UseYn);

                try
                {
                    connection.Open();

                    if (command.ExecuteNonQuery() == 0)
                    {
                        throw new ArgumentException("수정할 BOM 정보를 찾을 수 없습니다. 목록을 다시 조회해주세요.");
                    }
                }
                catch (SqlException ex)
                {
                    throw new Exception("BOM 수정 중 오류가 발생했습니다.", ex);
                }
            }
        }
    }
}
