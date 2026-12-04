using System;
using Microsoft.Data.SqlClient;
using static MonamiMes.WinForms.Repositories.DbTransactionRunner;

namespace MonamiMes.WinForms.Repositories
{
    /// <summary>
    /// 실적/불량/출하 트랜잭션에서 함께 쓰는 SQL
    /// </summary>
    internal static class ProductionSql
    {
        internal class WorkOrderInfo
        {
            public int WorkOrderId;
            public int SoId;
            public int ItemId;
            public int ProcessId;
            public int ProcessSeq;
            public int OrderQty;
            public string OrderStatus = string.Empty;
            public string SoNo = string.Empty;
            public string SoStatus = string.Empty;
            public string ProcessType = string.Empty;
            public bool IsFinal;
            public string LotNo => $"{SoNo}-{ProcessSeq:D3}";
        }

        /// <summary>
        /// 작업지시를 잠그고 조회합니다.
        /// </summary>
        public static WorkOrderInfo LockWorkOrder(SqlConnection connection, SqlTransaction transaction, int workOrderId)
        {
            const string query = @"
                SELECT w.SoId, w.ItemId, w.ProcessId, w.ProcessSeq, w.OrderQty, w.OrderStatus,
                       s.SoNo, s.SoStatus, p.ProcessType,
                       (SELECT MAX(x.ProcessSeq) FROM dbo.WorkOrderMaster x WHERE x.SoId = w.SoId) AS MaxSeq
                FROM dbo.WorkOrderMaster w WITH (UPDLOCK)
                INNER JOIN dbo.SalesOrderMaster s ON w.SoId = s.SoId
                INNER JOIN dbo.ProcessMaster p ON w.ProcessId = p.ProcessId
                WHERE w.WorkOrderId = @WorkOrderId;";

            using (var command = Command(connection, transaction, query, ("@WorkOrderId", workOrderId)))
            using (var reader = command.ExecuteReader())
            {
                if (!reader.Read())
                {
                    throw new ArgumentException("수주에 연결된 작업지시를 찾을 수 없습니다.");
                }

                var info = new WorkOrderInfo
                {
                    WorkOrderId = workOrderId,
                    SoId = (int)reader["SoId"],
                    ItemId = (int)reader["ItemId"],
                    ProcessId = (int)reader["ProcessId"],
                    ProcessSeq = (int)reader["ProcessSeq"],
                    OrderQty = (int)reader["OrderQty"],
                    OrderStatus = (string)reader["OrderStatus"],
                    SoNo = (string)reader["SoNo"],
                    SoStatus = (string)reader["SoStatus"],
                    ProcessType = (string)reader["ProcessType"]
                };
                info.IsFinal = info.ProcessSeq == (int)reader["MaxSeq"];
                return info;
            }
        }

        public static void CheckDefectType(SqlConnection connection, SqlTransaction transaction,
            int defectTypeId, string processType)
        {
            var count = (int)Scalar(connection, transaction, @"
                SELECT COUNT(1) FROM dbo.DefectTypeMaster
                WHERE DefectTypeId = @Id AND ProcessType = @ProcessType AND UseYn = 'Y';",
                ("@Id", defectTypeId), ("@ProcessType", processType))!;

            if (count == 0)
            {
                throw new ArgumentException("해당 공정에서 사용할 수 없는 불량유형입니다.");
            }
        }

        /// <summary>
        /// 실적 등록 전 검증 후 공정 LOT를 생성하거나 양품수량을 누적합니다.
        /// </summary>
        public static (WorkOrderInfo Info, int LotId) AddToProcessLot(SqlConnection connection,
            SqlTransaction transaction, int workOrderId, int equipmentId, int? defectTypeId,
            int goodQty, bool isFinalScreen)
        {
            var info = LockWorkOrder(connection, transaction, workOrderId);

            if (info.OrderStatus != "WAIT" && info.OrderStatus != "PROGRESS")
            {
                throw new ArgumentException("이미 완료되었거나 취소된 작업지시입니다.");
            }

            if (info.IsFinal != isFinalScreen)
            {
                throw new ArgumentException("이 화면에서 등록할 수 있는 공정이 아닙니다.");
            }

            var equipmentCount = (int)Scalar(connection, transaction, @"
                SELECT COUNT(1) FROM dbo.EquipmentMaster
                WHERE EquipmentId = @Id AND ProcessId = @ProcessId AND UseYn = 'Y';",
                ("@Id", equipmentId), ("@ProcessId", info.ProcessId))!;

            if (equipmentCount == 0)
            {
                throw new ArgumentException("선택한 설비는 해당 공정의 설비가 아닙니다.");
            }

            if (defectTypeId.HasValue)
            {
                CheckDefectType(connection, transaction, defectTypeId.Value, info.ProcessType);
            }

            var existingLotId = Scalar(connection, transaction,
                "SELECT LotId FROM dbo.LotMaster WITH (UPDLOCK, HOLDLOCK) WHERE LotNo = @LotNo;",
                ("@LotNo", info.LotNo));

            int lotId;
            if (existingLotId == null)
            {
                lotId = (int)Scalar(connection, transaction, @"
                    INSERT INTO dbo.LotMaster (LotNo, ItemId, LotQty)
                    OUTPUT INSERTED.LotId
                    VALUES (@LotNo, @ItemId, @LotQty);",
                    ("@LotNo", info.LotNo), ("@ItemId", info.ItemId), ("@LotQty", goodQty))!;
            }
            else
            {
                lotId = (int)existingLotId;
                Execute(connection, transaction,
                    "UPDATE dbo.LotMaster SET LotQty = LotQty + @Qty WHERE LotId = @LotId;",
                    ("@Qty", goodQty), ("@LotId", lotId));
            }

            return (info, lotId);
        }

        /// <summary>
        /// LOT 양품수량이 지시수량 이상이면 DONE, 아니면 PROGRESS
        /// </summary>
        public static void RefreshStatus(SqlConnection connection, SqlTransaction transaction,
            int workOrderId, int lotId)
        {
            Execute(connection, transaction, @"
                UPDATE dbo.WorkOrderMaster
                SET OrderStatus = CASE WHEN (SELECT LotQty FROM dbo.LotMaster WHERE LotId = @LotId) >= OrderQty
                                       THEN 'DONE' ELSE 'PROGRESS' END
                WHERE WorkOrderId = @WorkOrderId;",
                ("@LotId", lotId), ("@WorkOrderId", workOrderId));
        }

        // 완제품 재고 = 최종실적 LOT의 양품수량 합 - 누적 출하수량
        public const string StockExpression = @"
            (SELECT ISNULL(SUM(l.LotQty), 0) FROM dbo.LotMaster l
              WHERE l.ItemId = {0} AND EXISTS (SELECT 1 FROM dbo.AssemblyResult a WHERE a.LotId = l.LotId))
          - (SELECT ISNULL(SUM(h.ShippedQty), 0) FROM dbo.SalesShipping h
              INNER JOIN dbo.SalesOrderMaster o ON h.SoId = o.SoId
              WHERE o.ItemId = {0})";

        /// <summary>
        /// 품목 행을 잠근 뒤 재고를 조회합니다. (동시 출하/불량 처리로 재고가 음수가 되는 것을 방지)
        /// </summary>
        public static int LockAndGetStock(SqlConnection connection, SqlTransaction transaction, int itemId)
        {
            Scalar(connection, transaction,
                "SELECT ItemId FROM dbo.ItemMaster WITH (UPDLOCK) WHERE ItemId = @ItemId;", ("@ItemId", itemId));

            return (int)Scalar(connection, transaction,
                "SELECT " + string.Format(StockExpression, "@ItemId") + ";", ("@ItemId", itemId))!;
        }
    }
}
