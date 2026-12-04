using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using MonamiMes.WinForms.Models;

namespace MonamiMes.WinForms.Repositories
{
    /// <summary>
    /// AssemblyResult(조립/검사 실적) 테이블에 대한 CRUD 로직을 담당하는 Repository 클래스
    /// LOT 생성과 실적 등록을 하나의 트랜잭션으로 함께 처리
    /// </summary>
    public class AssemblyResultRepository
    {
        /// <summary>
        /// 조립/검사 실적 전체 목록을 최신순으로 조회합니다.
        /// WorkOrderMaster, ProcessMaster, EquipmentMaster, LotMaster, DefectTypeMaster와
        /// JOIN하여 화면 표시에 필요한 이름들을 함께 조회합니다.
        /// </summary>
        public List<AssemblyResultDto> GetAll()
        {
            var resultList = new List<AssemblyResultDto>();

            const string query = @"
                SELECT r.ResultId, r.WorkOrderId, r.ProcessId, r.EquipmentId, r.LotId,
                       r.InputQty, r.InspectQty, r.GoodQty, r.DefectQty, r.DefectTypeId, r.ResultDate,
                       w.WorkOrderNo, p.ProcessName, e.EquipmentName, l.LotNo,
                       d.DefectName
                FROM dbo.AssemblyResult r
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
                            var dto = new AssemblyResultDto
                            {
                                ResultId = reader.GetInt32(reader.GetOrdinal("ResultId")),
                                WorkOrderId = reader.GetInt32(reader.GetOrdinal("WorkOrderId")),
                                ProcessId = reader.GetInt32(reader.GetOrdinal("ProcessId")),
                                EquipmentId = reader.GetInt32(reader.GetOrdinal("EquipmentId")),
                                LotId = reader.GetInt32(reader.GetOrdinal("LotId")),
                                InputQty = reader.GetInt32(reader.GetOrdinal("InputQty")),
                                InspectQty = reader.GetInt32(reader.GetOrdinal("InspectQty")),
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
                    throw new Exception("조립/검사 실적 목록 조회 중 오류가 발생했습니다.", ex);
                }
            }

            return resultList;
        }

        /// <summary>
        /// 공정 LOT 생성/누적, 실적 등록, 작업지시 상태 갱신을 하나의 트랜잭션으로 처리합니다.
        /// </summary>
        /// <returns>공정 LOT 번호</returns>
        public string RegisterAssemblyResult(AssemblyResultDto result)
        {
            return DbTransactionRunner.Run("최종공정 실적 등록 중 오류가 발생하여 전체 처리가 취소되었습니다.",
                (connection, transaction) =>
            {
                var (info, lotId) = ProductionSql.AddToProcessLot(connection, transaction, result.WorkOrderId,
                    result.EquipmentId, result.DefectTypeId, result.GoodQty, true);

                DbTransactionRunner.Execute(connection, transaction, @"
                    INSERT INTO dbo.AssemblyResult
                        (WorkOrderId, ProcessId, EquipmentId, LotId, InputQty, InspectQty, GoodQty, DefectQty, DefectTypeId)
                    VALUES
                        (@WorkOrderId, @ProcessId, @EquipmentId, @LotId, @InputQty, @InspectQty, @GoodQty, @DefectQty, @DefectTypeId);",
                    ("@WorkOrderId", result.WorkOrderId), ("@ProcessId", info.ProcessId),
                    ("@EquipmentId", result.EquipmentId), ("@LotId", lotId),
                    ("@InputQty", result.InputQty), ("@InspectQty", result.InspectQty), ("@GoodQty", result.GoodQty),
                    ("@DefectQty", result.DefectQty), ("@DefectTypeId", result.DefectTypeId));

                ProductionSql.RefreshStatus(connection, transaction, result.WorkOrderId, lotId);
                return info.LotNo;
            });
        }
    }
}
