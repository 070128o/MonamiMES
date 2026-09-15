using System;

namespace MonamiMes.WinForms.Models
{
    /// <summary>
    /// 작업지시(WorkOrderMaster) 테이블과 1:1 매핑되는 데이터 전달 객체(DTO)입니다.
    /// 생산할 품목/수량/납기 및 작지상태(대기/진행/완료/취소)를 표현합니다.
    /// </summary>
    public class WorkOrderMasterDto
    {
        /// <summary>
        /// 작업지시 고유 ID (PK, IDENTITY)
        /// </summary>
        public int WorkOrderId { get; set; }

        /// <summary>
        /// 작업지시번호 ex) "WO-20260915-001"
        /// </summary>
        public string WorkOrderNo { get; set; } = string.Empty;

        /// <summary>
        /// 생산 대상 품목 ID (FK -> ItemMaster.ItemId)
        /// </summary>
        public int ItemId { get; set; }

        /// <summary>
        /// 지시수량 (EA)
        /// </summary>
        public int OrderQty { get; set; }

        /// <summary>
        /// 작지상태: "WAIT"(대기), "PROGRESS"(진행), "DONE"(완료), "CANCEL"(취소)
        /// </summary>
        public string OrderStatus { get; set; } = "WAIT";

        /// <summary>
        /// 납기일자
        /// </summary>
        public DateTime DueDate { get; set; }

        /// <summary>
        /// 등록일시
        /// </summary>
        public DateTime CreatedDate { get; set; }

        /// <summary>
        /// 화면 표시용: 생산 대상 품목명 (JOIN 조회 결과, DB 테이블에는 없는 필드)
        /// </summary>
        public string ItemName { get; set; } = string.Empty;

        /// <summary>
        /// 화면 표시용: 생산 대상 품목코드 (JOIN 조회 결과, DB 테이블에는 없는 필드)
        /// </summary>
        public string ItemCode { get; set; } = string.Empty;
    }
}