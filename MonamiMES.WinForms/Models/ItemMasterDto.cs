using System;

namespace MonamiMes.WinForms.Models
{
    /// <summary>
    /// 품목정보(ItemMaster) 테이블과 1:1 매핑되는 데이터 전달 객체(DTO)
    /// </summary>
    public class ItemMasterDto
    {
        /// <summary>
        /// 품목 고유 ID (PK, IDENTITY)
        /// </summary>
        public int ItemId { get; set; }

        /// <summary>
        /// 품목코드 ex) FG-153-BLK
        /// </summary>
        public string ItemCode { get; set; } = string.Empty;

        /// <summary>
        /// 품목명 ex) 모나미153 볼펜(흑)
        /// </summary>
        public string ItemName { get; set; } = string.Empty;

        /// <summary>
        /// 품목구분 코드: RAW 원자재, SEMI 반제품, FINISHED 완제품
        /// </summary>
        public string ItemType { get; set; } = string.Empty;

        /// <summary>
        /// 화면 표시용: 품목구분 한글명 (DB 테이블에는 없는 필드)
        /// </summary>
        public string ItemTypeName => ItemTypeCode.ToName(ItemType);

        /// <summary>
        /// 수량 단위(EA)
        /// </summary>
        public string Unit { get; set; } = "EA";

        /// <summary>
        /// 안전재고 수량
        /// </summary>
        public int SafetyStock { get; set; }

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
