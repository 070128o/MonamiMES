using System;

namespace MonamiMes.WinForms.Models
{
    /// <summary>
    /// 작업지시(WorkOrderMaster) DTO. 수주에서 생성된 작업지시는 SoId/ProcessId/ProcessSeq를 가짐
    /// </summary>
    public class WorkOrderMasterDto
    {
        public int WorkOrderId { get; set; }
        public string WorkOrderNo { get; set; } = string.Empty;
        public int ItemId { get; set; }
        public int OrderQty { get; set; }
        public string OrderStatus { get; set; } = "WAIT";
        public DateTime DueDate { get; set; }
        public DateTime CreatedDate { get; set; }

        public int? SoId { get; set; }        // 기존 수동 작업지시는 null
        public int? ProcessId { get; set; }
        public int? ProcessSeq { get; set; }

        // ===== 화면 표시용: JOIN 조회 결과 =====
        public string ItemName { get; set; } = string.Empty;
        public string ItemCode { get; set; } = string.Empty;
        public string SoNo { get; set; } = string.Empty;
        public string ProcessName { get; set; } = string.Empty;
        public string ProcessType { get; set; } = string.Empty;
        public int LotQty { get; set; }       // 해당 공정 LOT의 현재 양품수량

        // 공정 LOT 번호 ex) 20261204-001-001
        public string LotNo => ProcessSeq.HasValue && SoNo.Length > 0 ? $"{SoNo}-{ProcessSeq.Value:D3}" : string.Empty;

        // 콤보박스 표시용
        public string DisplayName => $"{LotNo} {ProcessName} (양품 {LotQty}/{OrderQty})";
    }
}
