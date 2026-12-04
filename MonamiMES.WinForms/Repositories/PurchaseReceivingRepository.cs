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
                       p.PoNo, p.OrderQty, i.ItemCode, i.ItemName, l.LotNo
                FROM dbo.PurchaseReceiving r
                INNER JOIN dbo.PurchaseOrderMaster p ON r.PoId = p.PoId
                INNER JOIN dbo.ItemMaster i ON p.ItemId = i.ItemId
                LEFT JOIN dbo.LotMaster l ON r.LotId = l.LotId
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
                                ItemName = reader.GetString(reader.GetOrdinal("ItemName")),
                                // 기존 입고 건은 LOT가 없으므로 빈 값
                                LotNo = reader.IsDBNull(reader.GetOrdinal("LotNo"))
                                    ? string.Empty
                                    : reader.GetString(reader.GetOrdinal("LotNo"))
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
        /// 발주상태 변경, 원자재 LOT 생성, 입고 등록을 하나의 트랜잭션으로 처리합니다.
        /// </summary>
        /// <returns>생성된 원자재 LOT 번호</returns>
        public string RegisterReceiving(PurchaseReceivingDto receiving)
        {
            using (var connection = new SqlConnection(DbConfig.ConnectionString))
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // 1. 대기 상태인 발주만 RECEIVED로 변경 (중복 입고 방지)
                        const string updateQuery = @"
                            UPDATE dbo.PurchaseOrderMaster
                            SET PoStatus = 'RECEIVED'
                            OUTPUT INSERTED.ItemId
                            WHERE PoId = @PoId AND PoStatus = 'WAIT';";

                        int itemId;
                        using (var updateCommand = new SqlCommand(updateQuery, connection, transaction))
                        {
                            updateCommand.Parameters.AddWithValue("@PoId", receiving.PoId);

                            if (updateCommand.ExecuteScalar() is not int foundItemId)
                            {
                                throw new ArgumentException("이미 입고되었거나 취소된 발주입니다. 목록을 다시 조회해주세요.");
                            }

                            itemId = foundItemId;
                        }

                        // 2. 원자재 LOT 생성
                        string lotNo = CreateRawLotNo(connection, transaction);

                        const string lotInsertQuery = @"
                            INSERT INTO dbo.LotMaster (LotNo, ItemId, LotQty)
                            OUTPUT INSERTED.LotId
                            VALUES (@LotNo, @ItemId, @LotQty);";

                        int lotId;
                        using (var lotCommand = new SqlCommand(lotInsertQuery, connection, transaction))
                        {
                            lotCommand.Parameters.AddWithValue("@LotNo", lotNo);
                            lotCommand.Parameters.AddWithValue("@ItemId", itemId);
                            lotCommand.Parameters.AddWithValue("@LotQty", receiving.ReceivedQty);
                            lotId = (int)lotCommand.ExecuteScalar();
                        }

                        // 3. 입고 내역 등록 (생성한 LOT 연결)
                        const string insertQuery = @"
                            INSERT INTO dbo.PurchaseReceiving (PoId, ReceivedQty, LotId)
                            VALUES (@PoId, @ReceivedQty, @LotId);";

                        using (var insertCommand = new SqlCommand(insertQuery, connection, transaction))
                        {
                            insertCommand.Parameters.AddWithValue("@PoId", receiving.PoId);
                            insertCommand.Parameters.AddWithValue("@ReceivedQty", receiving.ReceivedQty);
                            insertCommand.Parameters.AddWithValue("@LotId", lotId);
                            insertCommand.ExecuteNonQuery();
                        }

                        transaction.Commit();
                        return lotNo;
                    }
                    catch (ArgumentException)
                    {
                        transaction.Rollback();
                        throw;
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
        /// 원자재 LOT 번호를 채번합니다. ex) RM-20261204-001
        /// </summary>
        private static string CreateRawLotNo(SqlConnection connection, SqlTransaction transaction)
        {
            string prefix = $"RM-{DateTime.Today:yyyyMMdd}-";

            // UPDLOCK, HOLDLOCK: 트랜잭션이 끝날 때까지 다른 사용자가 같은 번호를 가져가지 못하게 잠금
            const string query = @"
                SELECT ISNULL(MAX(CAST(RIGHT(LotNo, 3) AS INT)), 0)
                FROM dbo.LotMaster WITH (UPDLOCK, HOLDLOCK)
                WHERE LotNo LIKE @Prefix + '[0-9][0-9][0-9]';";

            using (var command = new SqlCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue("@Prefix", prefix);
                int next = (int)command.ExecuteScalar() + 1;

                if (next > 999)
                {
                    throw new ArgumentException("오늘 생성할 수 있는 원자재 LOT 번호(999개)를 모두 사용했습니다.");
                }

                return $"{prefix}{next:D3}";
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


