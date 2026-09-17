using System;

namespace MonamiMes.WinForms.Models
{
    /// <summary>
    /// 구매발주(PurchaseOrderMaster) 테이블과 1:1 매핑되는 데이터 전달 객체(DTO)
    /// 원자재/부자재의 구매 발주 정보 및 발주상태(대기/입고완료/취소)를 표현
    /// </summary>
    public class PurchaseOrderMasterDto
    {
        public int PoId { get; set; }
        public string PoNo { get; set; } = string.Empty;
        public int ItemId { get; set; }
        public int OrderQty { get; set; }
        public string PoStatus { get; set; } = "WAIT";
        public DateTime ExpectedDate { get; set; }
        public DateTime CreatedDate { get; set; }

        // ===== 화면 표시용: JOIN 조회 결과 =====
        public string ItemCode { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;
    }
}