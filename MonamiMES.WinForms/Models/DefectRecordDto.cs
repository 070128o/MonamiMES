using System;

namespace MonamiMes.WinForms.Models
{
    /// <summary>
    /// 불량 등록 이력(DefectRecord) DTO
    /// </summary>
    public class DefectRecordDto
    {
        public int DefectRecordId { get; set; }
        public int WorkOrderId { get; set; }
        public int DefectTypeId { get; set; }
        public int DefectQty { get; set; }
        public DateTime CreatedDate { get; set; }

        // ===== 화면 표시용 =====
        public string WorkOrderNo { get; set; } = string.Empty;
        public string DefectName { get; set; } = string.Empty;
    }
}
