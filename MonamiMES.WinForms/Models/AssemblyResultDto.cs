using System;

namespace MonamiMes.WinForms.Models
{
    /// <summary>
    /// 조립/검사 실적(AssemblyResult) 테이블과 1:1 매핑되는 데이터 전달 객체(DTO)
    /// 최종공정(조립+검사)에서의 생산 실적(투입/검사/양품/불량 수량)을 표현
    /// </summary>
    public class AssemblyResultDto
    {
        /// <summary>
        /// 실적 고유 ID (PK, IDENTITY)
        /// </summary>
        public int ResultId { get; set; }

        /// <summary>
        /// 대상 작업지시 ID (FK -> WorkOrderMaster.WorkOrderId)
        /// </summary>
        public int WorkOrderId { get; set; }

        /// <summary>
        /// 실적이 발생한 공정 ID (FK -> ProcessMaster.ProcessId)
        /// </summary>
        public int ProcessId { get; set; }

        /// <summary>
        /// 실적이 발생한 설비 ID (FK -> EquipmentMaster.EquipmentId)
        /// </summary>
        public int EquipmentId { get; set; }

        /// <summary>
        /// 생성된 LOT ID (완제품, FK -> LotMaster.LotId)
        /// </summary>
        public int LotId { get; set; }

        /// <summary>
        /// 투입수량 (반제품 투입량, EA)
        /// </summary>
        public int InputQty { get; set; }

        /// <summary>
        /// 검사수량 (노크작동+잉크디스펜싱 검사를 거친 수량, EA)
        /// </summary>
        public int InspectQty { get; set; }

        /// <summary>
        /// 양품수량 (EA)
        /// </summary>
        public int GoodQty { get; set; }

        /// <summary>
        /// 불량수량 (EA)
        /// </summary>
        public int DefectQty { get; set; }

        /// <summary>
        /// 주요 불량유형 ID (FK -> DefectTypeMaster.DefectTypeId), 불량이 없으면 null
        /// </summary>
        public int? DefectTypeId { get; set; }

        /// <summary>
        /// 실적 등록일시
        /// </summary>
        public DateTime ResultDate { get; set; }

        // ===== 아래는 화면 표시용: JOIN 조회 결과, DB 테이블에는 없는 필드 =====

        /// <summary>
        /// 화면 표시용: 대상 작업지시번호
        /// </summary>
        public string WorkOrderNo { get; set; } = string.Empty;

        /// <summary>
        /// 화면 표시용: 공정명
        /// </summary>
        public string ProcessName { get; set; } = string.Empty;

        /// <summary>
        /// 화면 표시용: 설비명
        /// </summary>
        public string EquipmentName { get; set; } = string.Empty;

        /// <summary>
        /// 화면 표시용: LOT번호
        /// </summary>
        public string LotNo { get; set; } = string.Empty;

        /// <summary>
        /// 화면 표시용: 불량유형명 (불량이 없으면 빈 문자열)
        /// </summary>
        public string DefectName { get; set; } = string.Empty;
    }
}