using System;

namespace MonamiMes.WinForms.Models
{
    /// <summary>
    /// 공정마스터(ProcessMaster) 테이블과 1:1 매핑되는 데이터 전달 객체(DTO)
    /// 실제 운영 중인 공정 각각(예: 사출1공정, 조립1공정)을 표현합니다.
    /// </summary>
    public class ProcessMasterDto
    {
        /// <summary>
        /// 공정 고유 ID (PK, IDENTITY)
        /// </summary>
        public int ProcessId { get; set; }

        /// <summary>
        /// 공정 코드 ex) "INJ-01"
        /// </summary>
        public string ProcessCode { get; set; } = string.Empty;

        /// <summary>
        /// 공정명 ex) "사출1공정"
        /// </summary>
        public string ProcessName { get; set; } = string.Empty;

        /// <summary>
        /// 공정구분: "INJECTION"(사출), "ASSEMBLY"(조립/검사)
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
