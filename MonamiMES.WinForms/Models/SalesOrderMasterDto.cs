using System;

namespace MonamiMes.WinForms.Models
{
    /// <summary>
    /// 영업수주(SalesOrderMaster) 테이블과 1:1 매핑되는 데이터 전달 객체(DTO)
    /// 고객의 완제품 주문 정보 및 수주상태(대기/출하완료/취소)를 표현
    /// </summary>
    public class SalesOrderMasterDto
    {
        public int SoId { get; set; }
        public string SoNo { get; set; } = string.Empty;
        public int ItemId { get; set; }
        public int OrderQty { get; set; }
        public string SoStatus { get; set; } = "WAIT";
        public DateTime DueDate { get; set; }
        public DateTime CreatedDate { get; set; }

        // ===== 화면 표시용: JOIN 조회 결과 =====
        public string ItemCode { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;
    }
}