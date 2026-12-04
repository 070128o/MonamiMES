using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using MonamiMes.WinForms.Models;

namespace MonamiMes.WinForms.Repositories
{
    /// <summary>
    /// 실적/불량 화면에서 사용하는 조회 전용 Repository
    /// </summary>
    public class WorkOrderQueryRepository
    {
        private const string SelectWorkOrder = @"
            SELECT w.WorkOrderId, w.WorkOrderNo, w.ItemId, w.OrderQty, w.OrderStatus, w.DueDate, w.CreatedDate,
                   w.SoId, w.ProcessId, w.ProcessSeq,
                   i.ItemCode, i.ItemName, s.SoNo, p.ProcessName, p.ProcessType, l.LotQty
            FROM dbo.WorkOrderMaster w
            INNER JOIN dbo.ItemMaster i ON w.ItemId = i.ItemId
            LEFT JOIN dbo.SalesOrderMaster s ON w.SoId = s.SoId
            LEFT JOIN dbo.ProcessMaster p ON w.ProcessId = p.ProcessId
            LEFT JOIN dbo.LotMaster l
                   ON l.LotNo = s.SoNo + N'-' + RIGHT(N'000' + CAST(w.ProcessSeq AS NVARCHAR(3)), 3) ";

        private const string MaxSeq =
            "(SELECT MAX(x.ProcessSeq) FROM dbo.WorkOrderMaster x WHERE x.SoId = w.SoId)";

        public List<WorkOrderMasterDto> GetAll()
        {
            return QueryWorkOrders("ORDER BY w.WorkOrderId DESC;");
        }

        /// <summary>
        /// 실적 등록 대상. isFinal=false면 중간공정만, true면 최종공정만 조회
        /// </summary>
        public List<WorkOrderMasterDto> GetResultTargets(bool isFinal)
        {
            string compare = isFinal ? "=" : "<";

            return QueryWorkOrders($@"
                WHERE w.SoId IS NOT NULL AND w.OrderStatus IN ('WAIT', 'PROGRESS')
                  AND w.ProcessSeq {compare} {MaxSeq}
                ORDER BY s.SoNo, w.ProcessSeq;");
        }

        /// <summary>
        /// 불량 등록 대상: 실적이 등록되었고 아직 출하완료되지 않은 작업지시
        /// </summary>
        public List<WorkOrderMasterDto> GetDefectTargets()
        {
            return QueryWorkOrders(@"
                WHERE w.SoId IS NOT NULL AND w.OrderStatus <> 'CANCEL' AND s.SoStatus = 'WAIT'
                  AND l.LotQty > 0
                  AND (EXISTS (SELECT 1 FROM dbo.InjectionResult r WHERE r.WorkOrderId = w.WorkOrderId)
                    OR EXISTS (SELECT 1 FROM dbo.AssemblyResult a WHERE a.WorkOrderId = w.WorkOrderId))
                ORDER BY s.SoNo, w.ProcessSeq;");
        }

        private static List<WorkOrderMasterDto> QueryWorkOrders(string condition)
        {
            return Query(SelectWorkOrder + condition, "작업지시 목록 조회 중 오류가 발생했습니다.", r => new WorkOrderMasterDto
            {
                WorkOrderId = (int)r["WorkOrderId"],
                WorkOrderNo = (string)r["WorkOrderNo"],
                ItemId = (int)r["ItemId"],
                OrderQty = (int)r["OrderQty"],
                OrderStatus = (string)r["OrderStatus"],
                DueDate = (DateTime)r["DueDate"],
                CreatedDate = (DateTime)r["CreatedDate"],
                SoId = r["SoId"] as int?,
                ProcessId = r["ProcessId"] as int?,
                ProcessSeq = r["ProcessSeq"] as int?,
                ItemCode = (string)r["ItemCode"],
                ItemName = (string)r["ItemName"],
                SoNo = r["SoNo"] as string ?? string.Empty,
                ProcessName = r["ProcessName"] as string ?? string.Empty,
                ProcessType = r["ProcessType"] as string ?? string.Empty,
                LotQty = r["LotQty"] as int? ?? 0
            });
        }

        public List<EquipmentMasterDto> GetEquipmentList(int processId)
        {
            return Query(@"
                SELECT EquipmentId, EquipmentCode, EquipmentName, ProcessId
                FROM dbo.EquipmentMaster
                WHERE UseYn = 'Y' AND ProcessId = @ProcessId
                ORDER BY EquipmentCode;",
                "설비 목록 조회 중 오류가 발생했습니다.",
                r => new EquipmentMasterDto
                {
                    EquipmentId = (int)r["EquipmentId"],
                    EquipmentCode = (string)r["EquipmentCode"],
                    EquipmentName = (string)r["EquipmentName"],
                    ProcessId = (int)r["ProcessId"]
                },
                ("@ProcessId", processId));
        }

        public List<DefectTypeMasterDto> GetDefectTypeList(string processType)
        {
            return Query(@"
                SELECT DefectTypeId, DefectCode, DefectName, ProcessType
                FROM dbo.DefectTypeMaster
                WHERE UseYn = 'Y' AND ProcessType = @ProcessType
                ORDER BY DefectCode;",
                "불량유형 목록 조회 중 오류가 발생했습니다.",
                r => new DefectTypeMasterDto
                {
                    DefectTypeId = (int)r["DefectTypeId"],
                    DefectCode = (string)r["DefectCode"],
                    DefectName = (string)r["DefectName"],
                    ProcessType = (string)r["ProcessType"]
                },
                ("@ProcessType", processType));
        }

        internal static List<T> Query<T>(string query, string errorMessage, Func<SqlDataReader, T> map,
            params (string Name, object Value)[] parameters)
        {
            var resultList = new List<T>();

            using (var connection = new SqlConnection(DbConfig.ConnectionString))
            using (var command = new SqlCommand(query, connection))
            {
                foreach (var (name, value) in parameters)
                {
                    command.Parameters.AddWithValue(name, value);
                }

                try
                {
                    connection.Open();

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            resultList.Add(map(reader));
                        }
                    }
                }
                catch (SqlException ex)
                {
                    throw new Exception(errorMessage, ex);
                }
            }

            return resultList;
        }
    }
}
