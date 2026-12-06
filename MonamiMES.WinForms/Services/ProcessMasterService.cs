using System;
using System.Collections.Generic;
using MonamiMes.WinForms.Models;
using MonamiMes.WinForms.Repositories;

namespace MonamiMes.WinForms.Services
{
    /// <summary>
    /// ProcessMaster에 대한 비즈니스 유효성 검증 및 흐름 제어를 담당하는 Service 클래스
    /// UI 레이어는 DB를 직접 다루지 않고, 반드시 이 Service를 통해서만 데이터를 처리
    /// </summary>
    public class ProcessMasterService
    {
        private readonly ProcessMasterRepository _processMasterRepository;

        /// <summary>
        /// ProcessMaster 테이블의 ProcessType 컬럼에 허용되는 값 목록 (DB의 CHECK 제약과 동일하게 유지)
        /// </summary>
        private static readonly string[] ValidProcessTypes = { "INJECTION", "ASSEMBLY" };

        public ProcessMasterService()
        {
            _processMasterRepository = new ProcessMasterRepository();
        }

        /// <summary>
        /// 사용 중인 공정 전체 목록을 조회합니다.
        /// </summary>
        public List<ProcessMasterDto> GetProcessMasterList()
        {
            return _processMasterRepository.GetAll();
        }

        /// <summary>
        /// 새로운 공정을 등록합니다. 등록 전 필수값 검증, 공정구분 유효성 검증,
        /// 중복 검증을 수행합니다.
        /// </summary>
        /// <exception cref="ArgumentException">필수값이 비어있거나, ProcessType이 유효하지 않거나, 이미 존재하는 공정코드인 경우</exception>
        public void RegisterProcessMaster(ProcessMasterDto process)
        {
            // 1. 필수 입력값 검증
            if (string.IsNullOrWhiteSpace(process.ProcessCode))
            {
                throw new ArgumentException("공정코드는 필수 입력 항목입니다.");
            }

            if (string.IsNullOrWhiteSpace(process.ProcessName))
            {
                throw new ArgumentException("공정명은 필수 입력 항목입니다.");
            }

            // 2. 공정구분(ProcessType) 유효성 검증 - DB CHECK 제약과 동일한 규칙을 Service 단에서도 미리 검증
            if (Array.IndexOf(ValidProcessTypes, process.ProcessType) < 0)
            {
                throw new ArgumentException(
                    "공정구분은 사출, 조립/검사 중 하나여야 합니다.");
            }

            // 3. 중복 등록 검증 (공정코드 중복 여부)
            bool isDuplicate = _processMasterRepository.ExistsByProcessCode(process.ProcessCode);

            if (isDuplicate)
            {
                throw new ArgumentException($"이미 존재하는 공정코드입니다. (공정코드: {process.ProcessCode})");
            }

            // 4. 검증 통과 시 등록 실행
            _processMasterRepository.Insert(process);
        }

        /// <summary>
        /// 기존 공정의 공정명/공정구분/사용여부를 수정합니다. 공정코드는 변경할 수 없으며,
        /// 설비·공정순서·작업지시에서 사용 중인 공정은 공정구분을 바꿀 수 없습니다.
        /// </summary>
        /// <exception cref="ArgumentException">필수값이 비어있거나, 수정 대상이 없거나, 사용 중인 공정의 구분을 바꾸려는 경우</exception>
        public void UpdateProcessMaster(ProcessMasterDto process)
        {
            if (process.ProcessId <= 0)
            {
                throw new ArgumentException("수정할 공정을 목록에서 선택해주세요.");
            }

            if (string.IsNullOrWhiteSpace(process.ProcessName))
            {
                throw new ArgumentException("공정명은 필수 입력 항목입니다.");
            }

            if (Array.IndexOf(ValidProcessTypes, process.ProcessType) < 0)
            {
                throw new ArgumentException("공정구분은 사출, 조립/검사 중 하나여야 합니다.");
            }

            string? currentType = _processMasterRepository.GetProcessType(process.ProcessId);

            if (currentType == null)
            {
                throw new ArgumentException("수정할 공정 정보를 찾을 수 없습니다. 목록을 다시 조회해주세요.");
            }

            if (currentType != process.ProcessType && _processMasterRepository.IsProcessReferenced(process.ProcessId))
            {
                throw new ArgumentException(
                    "설비, 공정순서, 작업지시에서 사용 중인 공정은 공정구분을 변경할 수 없습니다.");
            }

            _processMasterRepository.Update(process);
        }
    }
}

