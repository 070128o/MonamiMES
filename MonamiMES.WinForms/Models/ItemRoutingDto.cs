using System;

namespace MonamiMes.WinForms.Models
{
    /// <summary>
    /// 품목별 공정순서(ItemRouting) 테이블과 매핑되는 DTO
    /// </summary>
    public class ItemRoutingDto
    {
        public int ItemRoutingId { get; set; }
        public int ItemId { get; set; }
        public int ProcessSeq { get; set; }   // 공정 순서 ex) 1, 2, 3
        public int ProcessId { get; set; }
        public string UseYn { get; set; } = "Y";
        public DateTime CreatedDate { get; set; }

        // 화면 표시용 (JOIN 조회 결과)
        public string ProcessCode { get; set; } = string.Empty;
        public string ProcessName { get; set; } = string.Empty;
        public string ProcessType { get; set; } = string.Empty;
        public string ProcessTypeName => ProcessType == "INJECTION" ? "사출" :
                                         ProcessType == "ASSEMBLY" ? "조립/검사" : ProcessType;
    }
}
