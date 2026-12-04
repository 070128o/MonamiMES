using System;

namespace MonamiMes.WinForms.Models
{
    /// <summary>
    /// 불량유형마스터(DefectTypeMaster) 테이블과 1:1 매핑되는 데이터 전달 객체(DTO)
    /// 실제 운영 중인 불량유형 각각(ex) 스크래치, 미성형, 치수불량)을 표현
    /// </summary>
    public class DefectTypeMasterDto
    {
        /// <summary>
        /// 불량유형 고유 ID (PK, IDENTITY)
        /// </summary>
        public int DefectTypeId { get; set; }

        /// <summary>
        /// 불량유형 코드 (ex) "DEF-SCR")
        /// </summary>
        public string DefectCode { get; set; } = string.Empty;

        /// <summary>
        /// 불량유형명 (ex) "스크래치")
        /// </summary>
        public string DefectName { get; set; } = string.Empty;

        /// <summary>
        /// 발생 공정구분: "INJECTION"(사출), "ASSEMBLY"(조립/검사)
        /// </summary>
        public string ProcessType { get; set; } = string.Empty;

        /// <summary>
        /// 화면 표시용 공정구분 한글명 (DB 컬럼 아님)
        /// </summary>
        public string ProcessTypeName => ProcessTypeCode.ToName(ProcessType);

        /// <summary>
        /// 사용 여부 (Y/N)
        /// </summary>
        public string UseYn { get; set; } = "Y";

        /// <summary>
        /// 등록일시
        /// </summary>
        public DateTime CreatedDate { get; set; }
    }
}
