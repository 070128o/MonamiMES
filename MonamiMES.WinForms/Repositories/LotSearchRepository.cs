using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using MonamiMes.WinForms.Models;

namespace MonamiMes.WinForms.Repositories
{
    /// <summary>
    /// LotMaster 테이블을 조회 전용으로 다루는 Repository 클래스입니다.
    /// LOT 생성/등록은 InjectionResultRepository, AssemblyResultRepository가
    /// 트랜잭션 내에서 처리하므로, 여기서는 조회만 담당합니다.
    /// </summary>
    public class LotSearchRepository
    {
        /// <summary>
        /// LOT 전체 목록을 최신순으로 조회합니다. ItemMaster와 JOIN하여 품목코드/품목명도 함께 조회합니다.
        /// </summary>
        public List<LotMasterDto> GetAll()
        {
            var resultList = new List<LotMasterDto>();

            const string query = @"
                SELECT l.LotId, l.LotNo, l.ItemId, l.LotQty, l.CreatedDate,
                       i.ItemCode, i.ItemName
                FROM dbo.LotMaster l
                INNER JOIN dbo.ItemMaster i ON l.ItemId = i.ItemId
                ORDER BY l.LotId DESC;";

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
                            resultList.Add(new LotMasterDto
                            {
                                LotId = reader.GetInt32(reader.GetOrdinal("LotId")),
                                LotNo = reader.GetString(reader.GetOrdinal("LotNo")),
                                ItemId = reader.GetInt32(reader.GetOrdinal("ItemId")),
                                LotQty = reader.GetInt32(reader.GetOrdinal("LotQty")),
                                CreatedDate = reader.GetDateTime(reader.GetOrdinal("CreatedDate")),
                                ItemCode = reader.GetString(reader.GetOrdinal("ItemCode")),
                                ItemName = reader.GetString(reader.GetOrdinal("ItemName"))
                            });
                        }
                    }
                }
                catch (SqlException ex)
                {
                    throw new Exception("LOT 목록 조회 중 오류가 발생했습니다.", ex);
                }
            }

            return resultList;
        }

        /// <summary>
        /// LOT번호(부분 검색)로 LOT 목록을 필터링하여 조회합니다.
        /// </summary>
        public List<LotMasterDto> SearchByLotNo(string keyword)
        {
            var resultList = new List<LotMasterDto>();

            const string query = @"
                SELECT l.LotId, l.LotNo, l.ItemId, l.LotQty, l.CreatedDate,
                       i.ItemCode, i.ItemName
                FROM dbo.LotMaster l
                INNER JOIN dbo.ItemMaster i ON l.ItemId = i.ItemId
                WHERE l.LotNo LIKE @Keyword
                ORDER BY l.LotId DESC;";

            using (var connection = new SqlConnection(DbConfig.ConnectionString))
            using (var command = new SqlCommand(query, connection))
            {
                // LIKE 검색을 위해 앞뒤로 % 와일드카드를 붙입니다. (부분 일치 검색)
                command.Parameters.AddWithValue("@Keyword", $"%{keyword}%");

                try
                {
                    connection.Open();

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            resultList.Add(new LotMasterDto
                            {
                                LotId = reader.GetInt32(reader.GetOrdinal("LotId")),
                                LotNo = reader.GetString(reader.GetOrdinal("LotNo")),
                                ItemId = reader.GetInt32(reader.GetOrdinal("ItemId")),
                                LotQty = reader.GetInt32(reader.GetOrdinal("LotQty")),
                                CreatedDate = reader.GetDateTime(reader.GetOrdinal("CreatedDate")),
                                ItemCode = reader.GetString(reader.GetOrdinal("ItemCode")),
                                ItemName = reader.GetString(reader.GetOrdinal("ItemName"))
                            });
                        }
                    }
                }
                catch (SqlException ex)
                {
                    throw new Exception("LOT 검색 중 오류가 발생했습니다.", ex);
                }
            }

            return resultList;
        }
    }
}