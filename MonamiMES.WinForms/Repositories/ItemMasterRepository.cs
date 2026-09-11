using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using Microsoft.Data.SqlClient;
using MonamiMes.WinForms.Models;

namespace MonamiMes.WinForms.Repositories
{
    ///<summary>
    ///ItemMaster 테이블에 대한 순수 CRUD 로직을 담당하는 클래스
    ///원자재, 반제품, 완제품 통합 품목정보를 다룬다
    /// </summary>
    public class ItemMasterRepository
    {
        ///<summary>
        ///사용여부 (UseYn='Y')인 품목 전체 목록을 품목코드 기준으로 조회
        ///</summary>
        public List<ItemMasterDto> GetAll()
        {
            var resultList = new List<ItemMasterDto>();

            const string query = @"
                SELECT ItemId, ItemCode, ItemName, ItemTypem Unit, SafetyStock, UseYn, CreatedDate
                FROM dbo.ItemMaster
                WHERE UseYn = 'Y'
                ORDER BY ItemCode";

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
                            var dto = new ItemMasterDto
                            {
                                ItemId = reader.GetInt32(reader.GetOrdinal("ItemId")),
                                ItemCode = reader.GetString(reader.GetOrdinal("ItemCode")),
                                ItemName = reader.GetString(reader.GetOrdinal("ItemName")),
                                ItemType = reader.GetString(reader.GetOrdinal("ItemType")),
                                Unit = reader.GetString(reader.GetOrdinal("Unit")),
                                SafetyStock = reader.GetInt32(reader.GetOrdinal("SafetyStock")),
                                UseYn = reader.GetString(reader.GetOrdinal("UseYn")),
                                CreatedDate = reader.GetDateTime(reader.GetOrdinal("CreatedDate"))
                            };
                            resultList.Add(dto);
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

        ///<summary>
        ///새로운 품목을 등록. Parameterized Query룰 사용해 SQL Injection을 방지
        /// </summary>
        public void Insert(ItemMasterDto item)
        {
            const string query = @"
                INSERT INTO dbo.ItemMaster (ItemCode, ItemName, ItemType, Unit, SafetyStock, UseYn)
                VALUES (@ItemCode, @ItemName, @ItemType, @Unit, @SafetyStock, @UseYn);";
            
            using (var connection = new SqlConnection(DbConfig.ConnectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@ItemCode", item.ItemCode);
                command.Parameters.AddWithValue("@ItemName", item.ItemName);
                command.Parameters.AddWithValue("@ItemType", item.ItemType);
                command.Parameters.AddWithValue("@Unit", item.Unit);
                command.Parameters.AddWithValue("@SafetyStock", item.SafetyStock);
                command.Parameters.AddWithValue("@UseYn", item.UseYn);

                try
                {
                    connection.Open();
                    command.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    throw new Exception("품목 등록 중 오류가 발생했습니다.", ex);
                }
            }
        }

        ///<summary>
        ///품목코드가 이미 존재하는지 확인(중복등록 방지)
        /// </summary>
        public bool ExistsByItemCode(string itemCode)
        {
            const string query = @"
                SELECT COUNT(1)
                FROM dbo.ItemMaster
                WHERE ItemCode = @ItemCode;";

            using (var connection = new SqlConnection(DbConfig.ConnectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@ItemCode", itemCode);

                try
                {
                    connection.Open();
                    int count = (int)command.ExecuteScalar();
                    return count > 0;
                }
                catch (SqlException ex)
                {
                    throw new Exception("품목코드 중복 환인 중 오류가 발생했습니다.", ex);
                }
            }
        }
    }
}