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
                    "공정구분은 INJECTION(사출), ASSEMBLY(조립/검사) 중 하나여야 합니다.");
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
    }
}