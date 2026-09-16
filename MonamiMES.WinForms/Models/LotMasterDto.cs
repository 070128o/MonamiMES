using System;

namespace MonamiMes.WinForms.Models
{
    /// <summary>
    /// LOT마스터(LotMaster) 테이블과 1:1 매핑되는 데이터 전달 객체(DTO)
    /// 생산 묶음(LOT) 단위 정보를 표현
    /// </summary>
    public class LotMasterDto
    {
        /// <summary>
        /// LOT 고유 ID (PK, IDENTITY)
        /// </summary>
        public int LotId { get; set; }

        /// <summary>
        /// LOT 번호 ex) "LOT-20260915-001"
        /// </summary>
        public string LotNo { get; set; } = string.Empty;

        /// <summary>
        /// 이 LOT의 대상 품목 ID (FK -> ItemMaster.ItemId)
        /// </summary>
        public int ItemId { get; set; }

        /// <summary>
        /// LOT 생성수량 (양품수량, EA)
        /// </summary>
        public int LotQty { get; set; }

        /// <summary>
        /// LOT 생성일시
        /// </summary>
        public DateTime CreatedDate { get; set; }

        /// <summary>
        /// 화면 표시용: 대상 품목코드 (JOIN 조회 결과, DB 테이블에는 없는 필드)
        /// </summary>
        public string ItemCode { get; set; } = string.Empty;

        /// <summary>
        /// 화면 표시용: 대상 품목명 (JOIN 조회 결과, DB 테이블에는 없는 필드)
        /// </summary>
        public string ItemName { get; set; } = string.Empty;
    }
}