using System;
using System.Collections.Generic;
using MonamiMes.WinForms.Models;
using static MonamiMes.WinForms.Repositories.DbTransactionRunner;

namespace MonamiMes.WinForms.Repositories
{
    /// <summary>
    /// 작업지시 조회/취소. 생성은 수주 등록 트랜잭션에서 처리
    /// </summary>
    public class WorkOrderMasterRepository
    {
        public List<WorkOrderMasterDto> GetAll()
        {
            return new WorkOrderQueryRepository().GetAll();
        }

        /// <summary>
        /// 수주 연결 작업지시는 같은 수주의 전체 작업지시와 수주를 함께 취소합니다.
        /// </summary>
        public void Cancel(int workOrderId)
        {
            Run("작업지시 취소 중 오류가 발생했습니다.", (connection, transaction) =>
            {
                var soId = Scalar(connection, transaction,
                    "SELECT SoId FROM dbo.WorkOrderMaster WITH (UPDLOCK) WHERE WorkOrderId = @Id;",
                    ("@Id", workOrderId));

                string target = soId == null ? "w.WorkOrderId = @Id" : "w.SoId = @Id";
                object id = soId ?? workOrderId;

                var used = (int)Scalar(connection, transaction, $@"
                    SELECT COUNT(1) FROM dbo.WorkOrderMaster w WITH (UPDLOCK, HOLDLOCK)
                    WHERE {target}
                      AND (EXISTS (SELECT 1 FROM dbo.InjectionResult r WHERE r.WorkOrderId = w.WorkOrderId)
                        OR EXISTS (SELECT 1 FROM dbo.AssemblyResult a WHERE a.WorkOrderId = w.WorkOrderId)
                        OR EXISTS (SELECT 1 FROM dbo.MaterialInput m WHERE m.WorkOrderId = w.WorkOrderId));",
                    ("@Id", id))!;

                if (used > 0)
                {
                    throw new ArgumentException("원자재 투입 또는 실적이 등록된 건은 취소할 수 없습니다.");
                }

                if (soId != null)
                {
                    int shipped = (int)Scalar(connection, transaction,
                        "SELECT COUNT(1) FROM dbo.SalesShipping WHERE SoId = @Id;", ("@Id", id))!;

                    if (shipped > 0)
                    {
                        throw new ArgumentException("출하가 등록된 수주는 취소할 수 없습니다.");
                    }

                    Execute(connection, transaction,
                        "UPDATE dbo.SalesOrderMaster SET SoStatus = 'CANCEL' WHERE SoId = @Id;", ("@Id", id));
                }

                return Execute(connection, transaction,
                    $"UPDATE w SET OrderStatus = 'CANCEL' FROM dbo.WorkOrderMaster w WHERE {target};", ("@Id", id));
            });
        }
    }
}
