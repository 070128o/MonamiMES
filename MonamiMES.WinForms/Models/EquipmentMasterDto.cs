using System;

namespace MonamiMes.WinForms.Models
{
    /// <summary>
    /// 설비마스터(EquipmentMaster) 테이블과 1:1 매핑되는 데이터 전달 객체(DTO)
    /// 각 공정에서 사용하는 실제 설비(사출성형기, 조립라인 등)를 표현
    /// </summary>
    public class EquipmentMasterDto
    {
        /// <summary>
        /// 설비 고유 ID (PK, IDENTITY)
        /// </summary>
        public int EquipmentId { get; set; }

        /// <summary>
        /// 설비 코드 ex) "INJ-M01"
        /// </summary>
        public string EquipmentCode { get; set; } = string.Empty;

        /// <summary>
        /// 설비명 ex) "사출성형기 1호기"
        /// </summary>
        public string EquipmentName { get; set; } = string.Empty;

        /// <summary>
        /// 이 설비가 속한 공정의 ID (FK -> ProcessMaster.ProcessId)
        /// </summary>
        public int ProcessId { get; set; }

        /// <summary>
        /// 사용 여부 (Y/N)
        /// </summary>
        public string UseYn { get; set; } = "Y";

        /// <summary>
        /// 등록일시
        /// </summary>
        public DateTime CreatedDate { get; set; }

        /// <summary>
        /// 화면 표시용: 이 설비가 속한 공정의 이름 (JOIN 조회 결과, DB 테이블에는 없는 필드)
        /// </summary>
        public string ProcessName { get; set; } = string.Empty;
    }
}