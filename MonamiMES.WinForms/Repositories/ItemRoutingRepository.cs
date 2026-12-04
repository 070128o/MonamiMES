using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using MonamiMes.WinForms.Models;

namespace MonamiMes.WinForms.Repositories
{
    /// <summary>
    /// ItemRouting 테이블 조회/저장을 담당하는 Repository
    /// </summary>
    public class ItemRoutingRepository
    {
        public List<ItemRoutingDto> GetByItemId(int itemId)
        {
            var resultList = new List<ItemRoutingDto>();

            const string query = @"
                SELECT r.ItemRoutingId, r.ItemId, r.ProcessSeq, r.ProcessId, r.UseYn, r.CreatedDate,
                       p.ProcessCode, p.ProcessName, p.ProcessType
                FROM dbo.ItemRouting r
                INNER JOIN dbo.ProcessMaster p ON r.ProcessId = p.ProcessId
                WHERE r.ItemId = @ItemId AND r.UseYn = 'Y'
                ORDER BY r.ProcessSeq;";

            using (var connection = new SqlConnection(DbConfig.ConnectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@ItemId", itemId);

                try
                {
                    connection.Open();

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            resultList.Add(new ItemRoutingDto
                            {
                                ItemRoutingId = reader.GetInt32(reader.GetOrdinal("ItemRoutingId")),
                                ItemId = reader.GetInt32(reader.GetOrdinal("ItemId")),
                                ProcessSeq = reader.GetInt32(reader.GetOrdinal("ProcessSeq")),
                                ProcessId = reader.GetInt32(reader.GetOrdinal("ProcessId")),
                                UseYn = reader.GetString(reader.GetOrdinal("UseYn")),
                                CreatedDate = reader.GetDateTime(reader.GetOrdinal("CreatedDate")),
                                ProcessCode = reader.GetString(reader.GetOrdinal("ProcessCode")),
                                ProcessName = reader.GetString(reader.GetOrdinal("ProcessName")),
                                ProcessType = reader.GetString(reader.GetOrdinal("ProcessType"))
                            });
                        }
                    }
                }
                catch (SqlException ex)
                {
                    throw new Exception("공정순서 조회 중 오류가 발생했습니다.", ex);
                }
            }

            return resultList;
        }

        /// <summary>
        /// 품목의 공정순서를 통째로 교체합니다. (삭제 후 1번부터 다시 등록, 한 트랜잭션)
        /// </summary>
        public void Replace(int itemId, IReadOnlyList<int> processIds)
        {
            using (var connection = new SqlConnection(DbConfig.ConnectionString))
            {
                try
                {
                    connection.Open();

                    using (var transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            const string deleteQuery = "DELETE FROM dbo.ItemRouting WHERE ItemId = @ItemId;";

                            using (var deleteCommand = new SqlCommand(deleteQuery, connection, transaction))
                            {
                                deleteCommand.Parameters.AddWithValue("@ItemId", itemId);
                                deleteCommand.ExecuteNonQuery();
                            }

                            const string insertQuery = @"
                                INSERT INTO dbo.ItemRouting (ItemId, ProcessSeq, ProcessId)
                                VALUES (@ItemId, @ProcessSeq, @ProcessId);";

                            for (int i = 0; i < processIds.Count; i++)
                            {
                                using (var insertCommand = new SqlCommand(insertQuery, connection, transaction))
                                {
                                    insertCommand.Parameters.AddWithValue("@ItemId", itemId);
                                    insertCommand.Parameters.AddWithValue("@ProcessSeq", i + 1);
                                    insertCommand.Parameters.AddWithValue("@ProcessId", processIds[i]);
                                    insertCommand.ExecuteNonQuery();
                                }
                            }

                            transaction.Commit();
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
                catch (SqlException ex)
                {
                    throw new Exception("공정순서 저장 중 오류가 발생하여 전체 처리가 취소되었습니다.", ex);
                }
            }
        }
    }
}
