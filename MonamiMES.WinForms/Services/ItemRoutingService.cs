using System;
using System.Collections.Generic;
using System.Linq;
using MonamiMes.WinForms.Models;
using MonamiMes.WinForms.Repositories;

namespace MonamiMes.WinForms.Services
{
    /// <summary>
    /// 품목별 공정순서의 검증과 흐름 제어를 담당하는 Service
    /// </summary>
    public class ItemRoutingService
    {
        private readonly ItemRoutingRepository _itemRoutingRepository = new ItemRoutingRepository();
        private readonly ProcessMasterRepository _processMasterRepository = new ProcessMasterRepository();
        private readonly SalesOrderMasterRepository _salesOrderMasterRepository = new SalesOrderMasterRepository();

        public List<ItemMasterDto> GetFinishedItemListForCombo()
        {
            return _salesOrderMasterRepository.GetFinishedItemList();
        }

        public List<ProcessMasterDto> GetProcessListForCombo()
        {
            return _processMasterRepository.GetAll();
        }

        public List<ItemRoutingDto> GetRoutingList(int itemId)
        {
            return _itemRoutingRepository.GetByItemId(itemId);
        }

        /// <summary>
        /// 목록의 순서대로 1번부터 공정순서를 저장합니다.
        /// </summary>
        /// <exception cref="ArgumentException">품목/공정이 없거나, 중복 공정이 있거나, 최종공정이 조립/검사가 아닌 경우</exception>
        public void SaveRouting(int itemId, IReadOnlyList<ItemRoutingDto> steps)
        {
            if (!_salesOrderMasterRepository.GetFinishedItemList().Any(item => item.ItemId == itemId))
            {
                throw new ArgumentException("완제품을 선택해야 합니다.");
            }

            if (steps.Count == 0)
            {
                throw new ArgumentException("공정을 1개 이상 추가해야 합니다.");
            }

            if (steps.Count > 999)
            {
                throw new ArgumentException("공정은 999개까지 등록할 수 있습니다.");
            }

            if (steps.Select(step => step.ProcessId).Distinct().Count() != steps.Count)
            {
                throw new ArgumentException("같은 공정을 두 번 등록할 수 없습니다.");
            }

            var processes = _processMasterRepository.GetAll().ToDictionary(p => p.ProcessId);

            if (steps.Any(step => !processes.ContainsKey(step.ProcessId)))
            {
                throw new ArgumentException("사용할 수 없는 공정이 포함되어 있습니다.");
            }

            if (processes[steps[steps.Count - 1].ProcessId].ProcessType != "ASSEMBLY")
            {
                throw new ArgumentException("마지막(최종) 공정은 조립/검사 공정이어야 합니다.");
            }

            _itemRoutingRepository.Replace(itemId, steps.Select(step => step.ProcessId).ToList());
        }
    }
}
