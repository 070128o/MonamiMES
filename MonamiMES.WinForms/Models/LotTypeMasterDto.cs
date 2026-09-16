using System;

namespace MonamiMes.WinForms.Models
{
    /// <summary>
    /// LOT유형마스터(LotTypeMaster) 테이블과 1:1 매핑되는 데이터 전달 객체(DTO)
    /// LOT의 물성 구분(ex) 원자재LOT, 반제품LOT, 완제품LOT)을 표현
    /// </summary>
    public class LotTypeMasterDto
    {
        public int LotTypeId { get; set; }
        public string LotTypeCode { get; set; } = string.Empty;
        public string LotTypeName { get; set; } = string.Empty;
        public string UseYn { get; set; } = "Y";
        public DateTime CreatedDate { get; set; }
    }
}