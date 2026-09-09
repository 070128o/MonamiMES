using System;

namespace MonanisMes.WinForms.Models {

    ///<summary>
    ///공통코드 CommonCode 테이블과 1:1 매핑되는 데이터 전달 객체(DTO)
    ///공정구분, 불량유형, LOT유형 등 시스템 전반의 공통 코드를 표현한다
    ///</summary>

    public class CommonCodeDto {
    
        ///<summary>
        ///공통코드 고유ID (PK. IDENTITY)
        ///</summary>
        public int CommonCodeId { get; set; }

        ///<summary>
        ///코드그룹 ex) PROC_TYPE, DEFECT_TYPE
        ///</summary>
        public string GroupCode { get; set; } = string.Empty;

        ///<summary>
        ///그룹 내 상세 코드 ex) INJECTION, ASSEMBLY
        ///</summary>
        public string DetailCode { get; set; } = string.Empty;

        ///<summary>
        ///코드명(화면 표시용) ex)사출공정
        ///</summary>
        public string CodeName { get; set; } = string.Empty;

        ///<summary>
        ///정렬순서
        ///</summary>
        public int SortOrder { get; set; }

        ///<summary>
        ///사용여부 Y/N
        ///</summary>
        public string UseYn { get; set; } = "Y";

        ///<summary>
        ///등록일시
        ///</summary>
        public DateTime CreatedDate { get; set; } 
    }


}

