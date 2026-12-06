using System;
using System.Collections.Generic;
using MonamiMes.WinForms.Models;
using MonamiMes.WinForms.Repositories;

namespace MonamiMes.WinForms.Services
{
    /// <summary>
    /// EquipmentMaster에 대한 비즈니스 유효성 검증 및 흐름 제어를 담당하는 Service 클래스
    /// UI 레이어는 DB를 직접 다루지 않고, 반드시 이 Service를 통해서만 데이터를 처리
    /// </summary>
    public class EquipmentMasterService
    {
        private readonly EquipmentMasterRepository _equipmentMasterRepository;

        public EquipmentMasterService()
        {
            _equipmentMasterRepository = new EquipmentMasterRepository();
        }

        /// <summary>
        /// 사용 중인 설비 전체 목록을 조회합니다. (소속 공정명 포함)
        /// </summary>
        public List<EquipmentMasterDto> GetEquipmentMasterList()
        {
            return _equipmentMasterRepository.GetAll();
        }

        /// <summary>
        /// 설비 등록 화면의 공정 선택 콤보박스를 채우기 위한 공정 목록을 조회
        /// </summary>
        public List<ProcessMasterDto> GetProcessListForCombo()
        {
            return _equipmentMasterRepository.GetActiveProcessList();
        }

        /// <summary>
        /// 새로운 설비를 등록합니다. 등록 전 필수값 검증, 소속 공정 선택 검증,
        /// 중복 검증을 수행합니다.
        /// </summary>
        /// <exception cref="ArgumentException">필수값이 비어있거나, 공정이 선택되지 않았거나, 이미 존재하는 설비코드인 경우</exception>
        public void RegisterEquipmentMaster(EquipmentMasterDto equipment)
        {
            // 1. 필수 입력값 검증
            if (string.IsNullOrWhiteSpace(equipment.EquipmentCode))
            {
                throw new ArgumentException("설비코드는 필수 입력 항목입니다.");
            }

            if (string.IsNullOrWhiteSpace(equipment.EquipmentName))
            {
                throw new ArgumentException("설비명은 필수 입력 항목입니다.");
            }

            // 2. 소속 공정 선택 여부 검증 (ProcessId는 기본값이 0이므로, 0이면 선택 안 한 것으로 판단)
            if (equipment.ProcessId <= 0)
            {
                throw new ArgumentException("소속 공정을 선택해야 합니다.");
            }

            // 3. 중복 등록 검증 (설비코드 중복 여부)
            bool isDuplicate = _equipmentMasterRepository.ExistsByEquipmentCode(equipment.EquipmentCode);

            if (isDuplicate)
            {
                throw new ArgumentException($"이미 존재하는 설비코드입니다. (설비코드: {equipment.EquipmentCode})");
            }

            // 4. 검증 통과 시 등록 실행
            _equipmentMasterRepository.Insert(equipment);
        }

        /// <summary>
        /// 기존 설비의 설비명/소속공정/사용여부를 수정합니다. 설비코드는 변경할 수 없으며,
        /// 실적 이력이 있는 설비는 소속공정을 바꿀 수 없습니다.
        /// </summary>
        /// <exception cref="ArgumentException">필수값이 비어있거나, 수정 대상이 없거나, 실적 이력이 있는 설비의 공정을 바꾸려는 경우</exception>
        public void UpdateEquipmentMaster(EquipmentMasterDto equipment)
        {
            if (equipment.EquipmentId <= 0)
            {
                throw new ArgumentException("수정할 설비를 목록에서 선택해주세요.");
            }

            if (string.IsNullOrWhiteSpace(equipment.EquipmentName))
            {
                throw new ArgumentException("설비명은 필수 입력 항목입니다.");
            }

            if (equipment.ProcessId <= 0)
            {
                throw new ArgumentException("소속 공정을 선택해야 합니다.");
            }

            int? currentProcessId = _equipmentMasterRepository.GetProcessId(equipment.EquipmentId);

            if (currentProcessId == null)
            {
                throw new ArgumentException("수정할 설비 정보를 찾을 수 없습니다. 목록을 다시 조회해주세요.");
            }

            if (currentProcessId != equipment.ProcessId && _equipmentMasterRepository.HasResultHistory(equipment.EquipmentId))
            {
                throw new ArgumentException(
                    "실적 이력이 있는 설비는 소속공정을 변경할 수 없습니다.");
            }

            _equipmentMasterRepository.Update(equipment);
        }
    }
}
