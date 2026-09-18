using System;

namespace MonamiMes.WinForms.Models
{
    /// <summary>
    /// 영업출하(SalesShipping) 테이블과 1:1 매핑되는 데이터 전달 객체(DTO)
    /// 수주된 완제품의 실제 출하 내역을 표현
    /// </summary>
    public class SalesShippingDto
    {
        public int ShippingId { get; set; }
        public int SoId { get; set; }
        public int ShippedQty { get; set; }
        public DateTime ShippedDate { get; set; }

        // ===== 화면 표시용: JOIN 조회 결과 =====
        public string SoNo { get; set; } = string.Empty;
        public string ItemCode { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;
        public int OrderQty { get; set; }
    }
}