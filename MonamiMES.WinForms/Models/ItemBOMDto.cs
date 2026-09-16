using System;

namespace MonamiMes.WinForms.Models
{
    /// <summary>
    /// BOM(ItemBOM) 테이블과 1:1 매핑되는 데이터 전달 객체(DTO)
    /// 상위 품목(완제품/반제품)을 구성하는 하위 품목(반제품/원자재)과 소요량을 표현
    /// </summary>
    public class ItemBOMDto
    {
        /// <summary>
        /// BOM 고유 ID (PK, IDENTITY)
        /// </summary>
        public int BomId { get; set; }

        /// <summary>
        /// 상위 품목 ID (완제품/반제품, FK -> ItemMaster.ItemId)
        /// </summary>
        public int ParentItemId { get; set; }

        /// <summary>
        /// 구성 품목 ID (반제품/원자재, FK -> ItemMaster.ItemId)
        /// </summary>
        public int ChildItemId { get; set; }

        /// <summary>
        /// 소요량 (상위품목 1개 생산 시 필요한 하위품목 수량, 소수점 허용)
        /// </summary>
        public decimal RequiredQty { get; set; }

        /// <summary>
        /// 사용 여부 (Y/N)
        /// </summary>
        public string UseYn { get; set; } = "Y";

        /// <summary>
        /// 등록일시
        /// </summary>
        public DateTime CreatedDate { get; set; }

        // ===== 아래는 화면 표시용: JOIN 조회 결과, DB 테이블에는 없는 필드 =====

        /// <summary>
        /// 화면 표시용: 상위 품목코드
        /// </summary>
        public string ParentItemCode { get; set; } = string.Empty;

        /// <summary>
        /// 화면 표시용: 상위 품목명
        /// </summary>
        public string ParentItemName { get; set; } = string.Empty;

        /// <summary>
        /// 화면 표시용: 구성 품목코드
        /// </summary>
        public string ChildItemCode { get; set; } = string.Empty;

        /// <summary>
        /// 화면 표시용: 구성 품목명
        /// </summary>
        public string ChildItemName { get; set; } = string.Empty;
    }
}