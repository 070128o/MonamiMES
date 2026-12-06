using System;
using System.Collections.Generic;
using MonamiMes.WinForms.Models;
using MonamiMes.WinForms.Repositories;

namespace MonamiMes.WinForms.Services
{
    ///<summary>
    ///CommonCode에 대한 비즈니스 유효성 검증 및 흐름 제어를 담당하는 클래스.
    ///UI 레이어는 DB룰 직접 다루지 않고 반드시 이 service를 통해서만 데이터를 처리
    /// </summary>
    public class CommonCodeService
    {
        private readonly CommonCodeRepository _commonCodeRepository;

        public CommonCodeService()
        {
            _commonCodeRepository = new CommonCodeRepository();
        }

        ///<summary>
        ///사용중인 공통코드 전체 목록을 조회
        /// </summary>
        public List<CommonCodeDto> GetCommonCodeList()
        {
            return _commonCodeRepository.GetAll();
        }

        ///<summary>
        ///새로운 공통코드 등록. 등록 전 필수값 검증 및 중복 검증을 수행
        /// </summary>
        /// <exception cref="ArgumentException"> 필수값이 비어있거나 이미 존재하는 코드인 경우</expection>
        public void RegisterCommonCode(CommonCodeDto commonCode)
        {
            //필수값입력검증
            if (string.IsNullOrWhiteSpace(commonCode.GroupCode))
            {
                throw new ArgumentException("그룹코드는 필수 입력 항목입니다.");
            }

            if (string.IsNullOrWhiteSpace(commonCode.DetailCode))
            {
                throw new ArgumentException("상세코드는 필수 입력 항목입니다.");
            }

            if (string.IsNullOrWhiteSpace(commonCode.CodeName))
            {
                throw new ArgumentException("코드명은 필수 압력 항목입니다");
            }

            //중복 등록 검증(같은 그룹코드+상세코드 조합이 이미 있는지)
            bool isDuplicate = _commonCodeRepository.ExistsByGroupAndDetail(
                commonCode.GroupCode, commonCode.DetailCode);

            if (isDuplicate)
            {
                throw new ArgumentException(
                    $"이미 존재하는 코드입니다. (그룹코드: {commonCode.GroupCode}, 상세코드: {commonCode.DetailCode})");
            }

            ///검증 통과 시 등록 실행
            _commonCodeRepository.Insert(commonCode);
        }

        /// <summary>
        /// 기존 공통코드의 코드명/정렬순서/사용여부를 수정합니다. 그룹코드와 상세코드는 변경할 수 없습니다.
        /// </summary>
        /// <exception cref="ArgumentException">수정 대상이 선택되지 않았거나 필수값이 비어있는 경우</exception>
        public void UpdateCommonCode(CommonCodeDto commonCode)
        {
            if (commonCode.CommonCodeId <= 0)
            {
                throw new ArgumentException("수정할 공통코드를 목록에서 선택해주세요.");
            }

            if (string.IsNullOrWhiteSpace(commonCode.CodeName))
            {
                throw new ArgumentException("코드명은 필수 입력 항목입니다.");
            }

            _commonCodeRepository.Update(commonCode);
        }
    }
}
