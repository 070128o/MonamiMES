using System;

namespace MonamiMes.WinForms.Models
{
    /// <summary>
    /// LOT등록유형마스터(LotRegTypeMaster) 테이블과 1:1 매핑되는 데이터 전달 객체(DTO)
    /// LOT이 생성된 경위(ex) 자동생성, 수동등록, 재작업)를 표현
    /// </summary>
    public class LotRegTypeMasterDto
    {
        public int LotRegTypeId { get; set; }
        public string LotRegTypeCode { get; set; } = string.Empty;
        public string LotRegTypeName { get; set; } = string.Empty;
        public string UseYn { get; set; } = "Y";
        public DateTime CreatedDate { get; set; }
    }
}