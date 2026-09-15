using System;

namespace MonamiMes.WinForms.Models
{
    /// <summary>
    /// 사용자마스터(UserMaster) 테이블과 1:1 매핑되는 데이터 전달 객체(DTO)입니다.
    /// 시스템 로그인 및 사용자 정보를 표현합니다.
    /// </summary>
    public class UserMasterDto
    {
        /// <summary>
        /// 사용자 고유 ID (PK, IDENTITY)
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// 로그인 아이디 (ex) "kim01")
        /// </summary>
        public string LoginId { get; set; } = string.Empty;

        /// <summary>
        /// 사용자명 (ex) "김철수")
        /// </summary>
        public string UserName { get; set; } = string.Empty;

        /// <summary>
        /// 비밀번호 (해시 처리된 값이 저장됨. 이 DTO 자체는 평문/해시 여부를 구분하지 않음)
        /// </summary>
        public string Password { get; set; } = string.Empty;

        /// <summary>
        /// 소속 부서 (ex) "생산1팀"), 선택 입력 항목
        /// </summary>
        public string? Department { get; set; }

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