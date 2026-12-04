using System;

namespace MonamiMes.WinForms.Models
{
    /// <summary>
    /// 구매입고(PurchaseReceiving) 테이블과 1:1 매핑되는 데이터 전달 객체(DTO)
    /// 발주된 원자재의 실제 입고 내역을 표현
    /// </summary>
    public class PurchaseReceivingDto
    {
        public int ReceivingId { get; set; }
        public int PoId { get; set; }
        public int ReceivedQty { get; set; }
        public DateTime ReceivedDate { get; set; }

        // ===== 화면 표시용: JOIN 조회 결과 =====
        public string PoNo { get; set; } = string.Empty;
        public string ItemCode { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;
        public int OrderQty { get; set; }
        public string LotNo { get; set; } = string.Empty;   // 입고 시 생성된 원자재 LOT ex) RM-20261204-001
    }
}


