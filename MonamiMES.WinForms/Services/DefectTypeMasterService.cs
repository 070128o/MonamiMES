using System;
using System.Collections.Generic;
using MonamiMes.WinForms.Models;
using MonamiMes.WinForms.Repositories;

namespace MonamiMes.WinForms.Services
{
    /// <summary>
    /// DefectTypeMaster에 대한 비즈니스 유효성 검증 및 흐름 제어를 담당하는 Service 클래스입니다.
    /// UI 레이어는 DB를 직접 다루지 않고, 반드시 이 Service를 통해서만 데이터를 처리합니다.
    /// </summary>
    public class DefectTypeMasterService
    {
        private readonly DefectTypeMasterRepository _defectTypeMasterRepository;

        /// <summary>
        /// DefectTypeMaster 테이블의 ProcessType 컬럼에 허용되는 값 목록입니다. (DB의 CHECK 제약과 동일하게 유지)
        /// </summary>
        private static readonly string[] ValidProcessTypes = { "INJECTION", "ASSEMBLY" };

        public DefectTypeMasterService()
        {
            _defectTypeMasterRepository = new DefectTypeMasterRepository();
        }

        /// <summary>
        /// 사용 중인 불량유형 전체 목록을 조회합니다.
        /// </summary>
        public List<DefectTypeMasterDto> GetDefectTypeMasterList()
        {
            return _defectTypeMasterRepository.GetAll();
        }

        /// <summary>
        /// 새로운 불량유형을 등록합니다. 등록 전 필수값 검증, 발생공정구분 유효성 검증,
        /// 중복 검증을 수행합니다.
        /// </summary>
        /// <exception cref="ArgumentException">필수값이 비어있거나, ProcessType이 유효하지 않거나, 이미 존재하는 불량코드인 경우</exception>
        public void RegisterDefectTypeMaster(DefectTypeMasterDto defectType)
        {
            // 1. 필수 입력값 검증
            if (string.IsNullOrWhiteSpace(defectType.DefectCode))
            {
                throw new ArgumentException("불량유형 코드는 필수 입력 항목입니다.");
            }

            if (string.IsNullOrWhiteSpace(defectType.DefectName))
            {
                throw new ArgumentException("불량유형명은 필수 입력 항목입니다.");
            }

            // 2. 발생공정구분(ProcessType) 유효성 검증 - DB CHECK 제약과 동일한 규칙을 Service 단에서도 미리 검증
            if (Array.IndexOf(ValidProcessTypes, defectType.ProcessType) < 0)
            {
                throw new ArgumentException(
                    "발생공정구분은 사출, 조립/검사 중 하나여야 합니다.");
            }

            // 3. 중복 등록 검증 (불량유형 코드 중복 여부)
            bool isDuplicate = _defectTypeMasterRepository.ExistsByDefectCode(defectType.DefectCode);

            if (isDuplicate)
            {
                throw new ArgumentException($"이미 존재하는 불량유형 코드입니다. (불량코드: {defectType.DefectCode})");
            }

            // 4. 검증 통과 시 등록 실행
            _defectTypeMasterRepository.Insert(defectType);
        }

        /// <summary>
        /// 기존 불량유형의 불량명/발생공정구분/사용여부를 수정합니다. 불량코드는 변경할 수 없으며,
        /// 실적·불량등록에서 사용 중인 불량유형은 공정구분을 바꿀 수 없습니다.
        /// </summary>
        /// <exception cref="ArgumentException">필수값이 비어있거나, 수정 대상이 없거나, 사용 중인 불량유형의 구분을 바꾸려는 경우</exception>
        public void UpdateDefectTypeMaster(DefectTypeMasterDto defectType)
        {
            if (defectType.DefectTypeId <= 0)
            {
                throw new ArgumentException("수정할 불량유형을 목록에서 선택해주세요.");
            }

            if (string.IsNullOrWhiteSpace(defectType.DefectName))
            {
                throw new ArgumentException("불량유형명은 필수 입력 항목입니다.");
            }

            if (Array.IndexOf(ValidProcessTypes, defectType.ProcessType) < 0)
            {
                throw new ArgumentException("발생공정구분은 사출, 조립/검사 중 하나여야 합니다.");
            }

            string? currentType = _defectTypeMasterRepository.GetProcessType(defectType.DefectTypeId);

            if (currentType == null)
            {
                throw new ArgumentException("수정할 불량유형 정보를 찾을 수 없습니다. 목록을 다시 조회해주세요.");
            }

            if (currentType != defectType.ProcessType && _defectTypeMasterRepository.IsDefectTypeReferenced(defectType.DefectTypeId))
            {
                throw new ArgumentException(
                    "실적 또는 불량등록에서 사용 중인 불량유형은 공정구분을 변경할 수 없습니다.");
            }

            _defectTypeMasterRepository.Update(defectType);
        }
    }
}
