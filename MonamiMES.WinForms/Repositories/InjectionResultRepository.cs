using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using MonamiMes.WinForms.Models;

namespace MonamiMes.WinForms.Repositories
{
    /// <summary>
    /// InjectionResult(사출실적) 테이블에 대한 CRUD 로직을 담당하는 Repository 클래스
    /// LOT 생성과 실적 등록을 하나의 트랜잭션으로 함께 처리합니다.
    /// </summary>
    public class InjectionResultRepository
    {
        /// <summary>
        /// 사출실적 전체 목록을 최신순으로 조회합니다.
        /// WorkOrderMaster, ProcessMaster, EquipmentMaster, LotMaster, DefectTypeMaster와
        /// JOIN하여 화면 표시에 필요한 이름들을 함께 조회합니다.
        /// DefectTypeId는 NULL 허용이므로 LEFT JOIN을 사용합니다.
        /// </summary>
        public List<InjectionResultDto> GetAll()
        {
            var resultList = new List<InjectionResultDto>();

            const string query = @"
                SELECT r.ResultId, r.WorkOrderId, r.ProcessId, r.EquipmentId, r.LotId,
                       r.InputQty, r.GoodQty, r.DefectQty, r.DefectTypeId, r.ResultDate,
                       w.WorkOrderNo, p.ProcessName, e.EquipmentName, l.LotNo,
                       d.DefectName
                FROM dbo.InjectionResult r
                INNER JOIN dbo.WorkOrderMaster w ON r.WorkOrderId = w.WorkOrderId
                INNER JOIN dbo.ProcessMaster p ON r.ProcessId = p.ProcessId
                INNER JOIN dbo.EquipmentMaster e ON r.EquipmentId = e.EquipmentId
                INNER JOIN dbo.LotMaster l ON r.LotId = l.LotId
                LEFT JOIN dbo.DefectTypeMaster d ON r.DefectTypeId = d.DefectTypeId
                ORDER BY r.ResultId DESC;";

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
                            var dto = new InjectionResultDto
                            {
                                ResultId = reader.GetInt32(reader.GetOrdinal("ResultId")),
                                WorkOrderId = reader.GetInt32(reader.GetOrdinal("WorkOrderId")),
                                ProcessId = reader.GetInt32(reader.GetOrdinal("ProcessId")),
                                EquipmentId = reader.GetInt32(reader.GetOrdinal("EquipmentId")),
                                LotId = reader.GetInt32(reader.GetOrdinal("LotId")),
                                InputQty = reader.GetInt32(reader.GetOrdinal("InputQty")),
                                GoodQty = reader.GetInt32(reader.GetOrdinal("GoodQty")),
                                DefectQty = reader.GetInt32(reader.GetOrdinal("DefectQty")),
                                DefectTypeId = reader.IsDBNull(reader.GetOrdinal("DefectTypeId"))
                                    ? null
                                    : reader.GetInt32(reader.GetOrdinal("DefectTypeId")),
                                ResultDate = reader.GetDateTime(reader.GetOrdinal("ResultDate")),
                                WorkOrderNo = reader.GetString(reader.GetOrdinal("WorkOrderNo")),
                                ProcessName = reader.GetString(reader.GetOrdinal("ProcessName")),
                                EquipmentName = reader.GetString(reader.GetOrdinal("EquipmentName")),
                                LotNo = reader.GetString(reader.GetOrdinal("LotNo")),
                                DefectName = reader.IsDBNull(reader.GetOrdinal("DefectName"))
                                    ? string.Empty
                                    : reader.GetString(reader.GetOrdinal("DefectName"))
                            };
                            resultList.Add(dto);
                        }
                    }
                }
                catch (SqlException ex)
                {
                    throw new Exception("사출실적 목록 조회 중 오류가 발생했습니다.", ex);
                }
            }

            return resultList;
        }

        /// <summary>
        /// LOT 생성과 사출실적 등록을 하나의 트랜잭션으로 함께 처리합니다.
        /// LotMaster에 LOT을 먼저 등록하고, 그 결과로 생긴 LotId를 사용해 InjectionResult를 등록합니다.
        /// 둘 중 하나라도 실패하면 전체가 취소(Rollback)됩니다.
        /// </summary>
        public void RegisterInjectionResult(LotMasterDto lot, InjectionResultDto result)
        {
            using (var connection = new SqlConnection(DbConfig.ConnectionString))
            {
                connection.Open();

                // 트랜잭션 시작: 이 시점부터 Commit()을 호출하기 전까지는 DB에 최종 반영되지 않습니다.
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // 1단계: LotMaster에 LOT 등록
                        const string lotInsertQuery = @"
                            INSERT INTO dbo.LotMaster (LotNo, ItemId, LotQty)
                            OUTPUT INSERTED.LotId
                            VALUES (@LotNo, @ItemId, @LotQty);";

                        int newLotId;

                        using (var lotCommand = new SqlCommand(lotInsertQuery, connection, transaction))
                        {
                            lotCommand.Parameters.AddWithValue("@LotNo", lot.LotNo);
                            lotCommand.Parameters.AddWithValue("@ItemId", lot.ItemId);
                            lotCommand.Parameters.AddWithValue("@LotQty", lot.LotQty);

                            // OUTPUT INSERTED.LotId 덕분에, 방금 생성된 LotId를 바로 반환받을 수 있습니다.
                            newLotId = (int)lotCommand.ExecuteScalar();
                        }

                        // 2단계: 방금 생성된 LotId를 사용하여 InjectionResult 등록
                        const string resultInsertQuery = @"
                            INSERT INTO dbo.InjectionResult
                                (WorkOrderId, ProcessId, EquipmentId, LotId, InputQty, GoodQty, DefectQty, DefectTypeId)
                            VALUES
                                (@WorkOrderId, @ProcessId, @EquipmentId, @LotId, @InputQty, @GoodQty, @DefectQty, @DefectTypeId);";

                        using (var resultCommand = new SqlCommand(resultInsertQuery, connection, transaction))
                        {
                            resultCommand.Parameters.AddWithValue("@WorkOrderId", result.WorkOrderId);
                            resultCommand.Parameters.AddWithValue("@ProcessId", result.ProcessId);
                            resultCommand.Parameters.AddWithValue("@EquipmentId", result.EquipmentId);
                            resultCommand.Parameters.AddWithValue("@LotId", newLotId);
                            resultCommand.Parameters.AddWithValue("@InputQty", result.InputQty);
                            resultCommand.Parameters.AddWithValue("@GoodQty", result.GoodQty);
                            resultCommand.Parameters.AddWithValue("@DefectQty", result.DefectQty);
                            resultCommand.Parameters.AddWithValue("@DefectTypeId", (object?)result.DefectTypeId ?? DBNull.Value);

                            resultCommand.ExecuteNonQuery();
                        }

                        // 두 INSERT 모두 성공했으므로, 트랜잭션을 최종 확정(Commit)합니다.
                        transaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        // 둘 중 하나라도 실패하면, 지금까지의 모든 변경을 취소(Rollback)합니다.
                        transaction.Rollback();
                        throw new Exception("사출실적 등록 중 오류가 발생하여 전체 처리가 취소되었습니다.", ex);
                    }
                }
            }
        }

        // ===== 아래는 화면의 콤보박스들을 채우기 위한 조회 메서드들 =====

        /// <summary>
        /// 작업지시 선택 콤보박스용: 대기(WAIT) 또는 진행(PROGRESS) 상태인 작업지시만 조회합니다.
        /// (이미 완료/취소된 지시는 실적 등록 대상이 아니므로 제외)
        /// </summary>
        public List<WorkOrderMasterDto> GetActiveWorkOrderList()
        {
            var resultList = new List<WorkOrderMasterDto>();

            const string query = @"
                SELECT w.WorkOrderId, w.WorkOrderNo, w.ItemId, w.OrderQty, w.OrderStatus, w.DueDate, w.CreatedDate,
                       i.ItemCode, i.ItemName
                FROM dbo.WorkOrderMaster w
                INNER JOIN dbo.ItemMaster i ON w.ItemId = i.ItemId
                WHERE w.OrderStatus IN ('WAIT', 'PROGRESS')
                ORDER BY w.WorkOrderNo;";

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
                            resultList.Add(new WorkOrderMasterDto
                            {
                                WorkOrderId = reader.GetInt32(reader.GetOrdinal("WorkOrderId")),
                                WorkOrderNo = reader.GetString(reader.GetOrdinal("WorkOrderNo")),
                                ItemId = reader.GetInt32(reader.GetOrdinal("ItemId")),
                                OrderQty = reader.GetInt32(reader.GetOrdinal("OrderQty")),
                                OrderStatus = reader.GetString(reader.GetOrdinal("OrderStatus")),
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
                    throw new Exception("작업지시 목록 조회 중 오류가 발생했습니다.", ex);
                }
            }

            return resultList;
        }

        /// <summary>
        /// 공정 선택 콤보박스용: 사출(INJECTION) 공정만 조회합니다.
        /// </summary>
        public List<ProcessMasterDto> GetInjectionProcessList()
        {
            var resultList = new List<ProcessMasterDto>();

            const string query = @"
                SELECT ProcessId, ProcessCode, ProcessName, ProcessType, UseYn, CreatedDate
                FROM dbo.ProcessMaster
                WHERE UseYn = 'Y' AND ProcessType = 'INJECTION'
                ORDER BY ProcessCode;";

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
                            resultList.Add(new ProcessMasterDto
                            {
                                ProcessId = reader.GetInt32(reader.GetOrdinal("ProcessId")),
                                ProcessCode = reader.GetString(reader.GetOrdinal("ProcessCode")),
                                ProcessName = reader.GetString(reader.GetOrdinal("ProcessName")),
                                ProcessType = reader.GetString(reader.GetOrdinal("ProcessType")),
                                UseYn = reader.GetString(reader.GetOrdinal("UseYn")),
                                CreatedDate = reader.GetDateTime(reader.GetOrdinal("CreatedDate"))
                            });
                        }
                    }
                }
                catch (SqlException ex)
                {
                    throw new Exception("공정 목록 조회 중 오류가 발생했습니다.", ex);
                }
            }

            return resultList;
        }

        /// <summary>
        /// 설비 선택 콤보박스용: 사용 중인 설비 전체를 조회합니다.
        /// </summary>
        public List<EquipmentMasterDto> GetActiveEquipmentList()
        {
            var resultList = new List<EquipmentMasterDto>();

            const string query = @"
                SELECT e.EquipmentId, e.EquipmentCode, e.EquipmentName, e.ProcessId, e.UseYn, e.CreatedDate,
                       p.ProcessName
                FROM dbo.EquipmentMaster e
                INNER JOIN dbo.ProcessMaster p ON e.ProcessId = p.ProcessId
                WHERE e.UseYn = 'Y' AND p.ProcessType = 'INJECTION'
                ORDER BY e.EquipmentCode;";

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
                            resultList.Add(new EquipmentMasterDto
                            {
                                EquipmentId = reader.GetInt32(reader.GetOrdinal("EquipmentId")),
                                EquipmentCode = reader.GetString(reader.GetOrdinal("EquipmentCode")),
                                EquipmentName = reader.GetString(reader.GetOrdinal("EquipmentName")),
                                ProcessId = reader.GetInt32(reader.GetOrdinal("ProcessId")),
                                UseYn = reader.GetString(reader.GetOrdinal("UseYn")),
                                CreatedDate = reader.GetDateTime(reader.GetOrdinal("CreatedDate")),
                                ProcessName = reader.GetString(reader.GetOrdinal("ProcessName"))
                            });
                        }
                    }
                }
                catch (SqlException ex)
                {
                    throw new Exception("설비 목록 조회 중 오류가 발생했습니다.", ex);
                }
            }

            return resultList;
        }

        /// <summary>
        /// 불량유형 선택 콤보박스용: 사출(INJECTION) 공정에서 발생하는 불량유형만 조회합니다.
        /// </summary>
        public List<DefectTypeMasterDto> GetInjectionDefectTypeList()
        {
            var resultList = new List<DefectTypeMasterDto>();

            const string query = @"
                SELECT DefectTypeId, DefectCode, DefectName, ProcessType, UseYn, CreatedDate
                FROM dbo.DefectTypeMaster
                WHERE UseYn = 'Y' AND ProcessType = 'INJECTION'
                ORDER BY DefectCode;";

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
                            resultList.Add(new DefectTypeMasterDto
                            {
                                DefectTypeId = reader.GetInt32(reader.GetOrdinal("DefectTypeId")),
                                DefectCode = reader.GetString(reader.GetOrdinal("DefectCode")),
                                DefectName = reader.GetString(reader.GetOrdinal("DefectName")),
                                ProcessType = reader.GetString(reader.GetOrdinal("ProcessType")),
                                UseYn = reader.GetString(reader.GetOrdinal("UseYn")),
                                CreatedDate = reader.GetDateTime(reader.GetOrdinal("CreatedDate"))
                            });
                        }
                    }
                }
                catch (SqlException ex)
                {
                    throw new Exception("불량유형 목록 조회 중 오류가 발생했습니다.", ex);
                }
            }

            return resultList;
        }
    }
}