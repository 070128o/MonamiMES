using System;
using System.Collections.Generic;
using MonamiMes.WinForms.Models;
using MonamiMes.WinForms.Repositories;

namespace MonamiMes.WinForms.Services
{
    /// <summary>
    /// AssemblyResult(조립/검사 실적)에 대한 비즈니스 유효성 검증 및 흐름 제어를 담당하는 Service 클래스
    /// LOT 생성과 실적 등록을 하나의 단위로 처리하며, 수량 간의 논리적 관계를 검증합니다.
    /// </summary>
    public class AssemblyResultService
    {
        private readonly AssemblyResultRepository _assemblyResultRepository;
        private readonly WorkOrderQueryRepository _queryRepository = new WorkOrderQueryRepository();

        public AssemblyResultService()
        {
            _assemblyResultRepository = new AssemblyResultRepository();
        }

        /// <summary>
        /// 조립/검사 실적 전체 목록을 조회합니다. (관련 이름 정보 포함)
        /// </summary>
        public List<AssemblyResultDto> GetAssemblyResultList()
        {
            return _assemblyResultRepository.GetAll();
        }

        public List<WorkOrderMasterDto> GetWorkOrderListForCombo()
        {
            return _queryRepository.GetResultTargets(isFinal: true);
        }

        public List<EquipmentMasterDto> GetEquipmentListForCombo(int processId)
        {
            return _queryRepository.GetEquipmentList(processId);
        }

        public List<DefectTypeMasterDto> GetDefectTypeListForCombo(string processType)
        {
            return _queryRepository.GetDefectTypeList(processType);
        }

        /// <summary>
        /// 새로운 조립/검사 실적을 등록합니다. LOT을 함께 생성하며, 등록 전 필수값 검증,
        /// 수량 간의 논리적 관계 검증(검사≤투입, 양품+불량≤검사), 중복 검증을 수행합니다.
        /// </summary>
        /// <param name="result">등록할 조립/검사 실적 정보</param>
        /// <exception cref="ArgumentException">필수값이 유효하지 않거나, 수량 관계가 맞지 않거나, 작업지시가 등록 대상이 아닌 경우</exception>
        public string RegisterAssemblyResult(AssemblyResultDto result)
        {
            // 1. 필수 선택값 검증 (작업지시/공정/설비)
            if (result.WorkOrderId <= 0)
            {
                throw new ArgumentException("작업지시를 선택해야 합니다.");
            }

            if (result.EquipmentId <= 0)
            {
                throw new ArgumentException("설비를 선택해야 합니다.");
            }

            if (result.InputQty <= 0)
            {
                throw new ArgumentException("투입수량은 0보다 커야 합니다.");
            }

            // 4. 검사수량/양품수량/불량수량이 음수가 될 수 없음
            if (result.InspectQty < 0)
            {
                throw new ArgumentException("검사수량은 0 이상이어야 합니다.");
            }

            if (result.GoodQty < 0)
            {
                throw new ArgumentException("양품수량은 0 이상이어야 합니다.");
            }

            if (result.DefectQty < 0)
            {
                throw new ArgumentException("불량수량은 0 이상이어야 합니다.");
            }

            // 5. 핵심 비즈니스 규칙 1: 검사수량은 투입수량을 초과할 수 없음
            //    (DB의 CHECK (InspectQty <= InputQty) 제약과 동일한 규칙을 Service 단에서도 미리 검증)
            if (result.InspectQty > result.InputQty)
            {
                throw new ArgumentException(
                    $"검사수량({result.InspectQty})은 투입수량({result.InputQty})을 초과할 수 없습니다.");
            }

            // 6. 핵심 비즈니스 규칙 2: 양품수량 + 불량수량은 검사수량을 초과할 수 없음
            //    (DB의 CHECK (GoodQty + DefectQty <= InspectQty) 제약과 동일한 규칙을 Service 단에서도 미리 검증)
            if (result.GoodQty + result.DefectQty > result.InspectQty)
            {
                throw new ArgumentException(
                    $"양품수량({result.GoodQty})과 불량수량({result.DefectQty})의 합이 " +
                    $"검사수량({result.InspectQty})을 초과할 수 없습니다.");
            }

            // 7. 불량수량이 0보다 큰데 불량유형이 선택되지 않은 경우 방지
            if (result.DefectQty > 0 && result.DefectTypeId == null)
            {
                throw new ArgumentException("불량수량이 있는 경우 불량유형을 반드시 선택해야 합니다.");
            }

            // 불량이 없으면 불량유형은 저장하지 않음
            if (result.DefectQty == 0)
            {
                result.DefectTypeId = null;
            }

            return _assemblyResultRepository.RegisterAssemblyResult(result);
        }
    }
}
