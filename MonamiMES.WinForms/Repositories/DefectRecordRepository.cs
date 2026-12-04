using System;
using System.Collections.Generic;
using MonamiMes.WinForms.Models;
using static MonamiMes.WinForms.Repositories.DbTransactionRunner;

namespace MonamiMes.WinForms.Repositories
{
    /// <summary>
    /// 실적 등록 완료 건의 추가 불량 등록
    /// </summary>
    public class DefectRecordRepository
    {
        public List<DefectRecordDto> GetAll()
        {
            return WorkOrderQueryRepository.Query(@"
                SELECT r.DefectRecordId, r.WorkOrderId, r.DefectTypeId, r.DefectQty, r.CreatedDate,
                       w.WorkOrderNo, d.DefectName
                FROM dbo.DefectRecord r
                INNER JOIN dbo.WorkOrderMaster w ON r.WorkOrderId = w.WorkOrderId
                INNER JOIN dbo.DefectTypeMaster d ON r.DefectTypeId = d.DefectTypeId
                ORDER BY r.DefectRecordId DESC;",
                "불량 이력 조회 중 오류가 발생했습니다.",
                r => new DefectRecordDto
                {
                    DefectRecordId = (int)r["DefectRecordId"],
                    WorkOrderId = (int)r["WorkOrderId"],
                    DefectTypeId = (int)r["DefectTypeId"],
                    DefectQty = (int)r["DefectQty"],
                    CreatedDate = (DateTime)r["CreatedDate"],
                    WorkOrderNo = (string)r["WorkOrderNo"],
                    DefectName = (string)r["DefectName"]
                });
        }

        /// <summary>
        /// 불량 이력 등록, LOT 양품수량 차감, 작업지시 상태 갱신을 하나의 트랜잭션으로 처리
        /// </summary>
        public void Register(DefectRecordDto record)
        {
            Run("불량 등록 중 오류가 발생하여 전체 처리가 취소되었습니다.", (connection, transaction) =>
            {
                var info = ProductionSql.LockWorkOrder(connection, transaction, record.WorkOrderId);

                if (info.OrderStatus == "CANCEL" || info.SoStatus != "WAIT")
                {
                    throw new ArgumentException("취소되었거나 출하완료된 건은 불량을 등록할 수 없습니다.");
                }

                var resultCount = (int)Scalar(connection, transaction, @"
                    SELECT (SELECT COUNT(1) FROM dbo.InjectionResult WHERE WorkOrderId = @Id)
                         + (SELECT COUNT(1) FROM dbo.AssemblyResult WHERE WorkOrderId = @Id);",
                    ("@Id", record.WorkOrderId))!;

                if (resultCount == 0)
                {
                    throw new ArgumentException("실적이 등록된 작업지시만 불량을 등록할 수 있습니다.");
                }

                ProductionSql.CheckDefectType(connection, transaction, record.DefectTypeId, info.ProcessType);

                int lotId, lotQty;
                using (var command = Command(connection, transaction,
                    "SELECT LotId, LotQty FROM dbo.LotMaster WITH (UPDLOCK) WHERE LotNo = @LotNo;",
                    ("@LotNo", info.LotNo)))
                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        throw new ArgumentException("공정 LOT를 찾을 수 없습니다.");
                    }

                    lotId = reader.GetInt32(0);
                    lotQty = reader.GetInt32(1);
                }

                if (record.DefectQty > lotQty)
                {
                    throw new ArgumentException($"불량수량이 LOT 양품수량({lotQty})을 초과합니다.");
                }

                // 최종공정은 이미 출하한 수량까지 불량 처리할 수 없음
                if (info.IsFinal)
                {
                    int stock = ProductionSql.LockAndGetStock(connection, transaction, info.ItemId);

                    if (record.DefectQty > stock)
                    {
                        throw new ArgumentException($"불량수량이 완제품 재고({Math.Max(stock, 0)})를 초과합니다.");
                    }
                }

                Execute(connection, transaction, @"
                    INSERT INTO dbo.DefectRecord (WorkOrderId, DefectTypeId, DefectQty)
                    VALUES (@WorkOrderId, @DefectTypeId, @DefectQty);",
                    ("@WorkOrderId", record.WorkOrderId), ("@DefectTypeId", record.DefectTypeId),
                    ("@DefectQty", record.DefectQty));

                Execute(connection, transaction,
                    "UPDATE dbo.LotMaster SET LotQty = LotQty - @Qty WHERE LotId = @LotId;",
                    ("@Qty", record.DefectQty), ("@LotId", lotId));

                ProductionSql.RefreshStatus(connection, transaction, record.WorkOrderId, lotId);
                return 0;
            });
        }
    }
}
