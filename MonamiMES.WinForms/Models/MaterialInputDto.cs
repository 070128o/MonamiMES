using System;

namespace MonamiMes.WinForms.Models
{
    /// <summary>
    /// 원자재투입(MaterialInput) 테이블과 1:1 매핑되는 데이터 전달 객체(DTO)
    /// PDA 스캔을 통한 작업지시별 자재 투입(소비) 내역을 표현합니다.
    /// </summary>
    public class MaterialInputDto
    {
        public int InputId { get; set; }
        public int WorkOrderId { get; set; }
        public int ItemId { get; set; }
        public int InputQty { get; set; }
        public DateTime InputDate { get; set; }

        // ===== 화면 표시용: JOIN 조회 결과 =====
        public string WorkOrderNo { get; set; } = string.Empty;
        public string ItemCode { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;
    }
}