using System;
using System.Collections.Generic;
using MonamiMes.WinForms.Models;
using MonamiMes.WinForms.Repositories;

namespace MonamiMes.WinForms.Services
{
    /// <summary>
    /// MaterialInput에 대한 비즈니스 유효성 검증 및 흐름 제어를 담당하는 Service 클래스
    /// </summary>
    public class MaterialInputService
    {
        private readonly MaterialInputRepository _materialInputRepository;

        public MaterialInputService()
        {
            _materialInputRepository = new MaterialInputRepository();
        }

        public List<MaterialInputDto> GetMaterialInputList()
        {
            return _materialInputRepository.GetAll();
        }

        public List<WorkOrderMasterDto> GetWorkOrderListForCombo()
        {
            return _materialInputRepository.GetActiveWorkOrderList();
        }

        public List<ItemMasterDto> GetMaterialListForCombo()
        {
            return _materialInputRepository.GetMaterialItemList();
        }

        public void RegisterMaterialInput(MaterialInputDto input)
        {
            if (input.WorkOrderId <= 0)
            {
                throw new ArgumentException("작업지시를 선택해야 합니다.");
            }

            if (input.ItemId <= 0)
            {
                throw new ArgumentException("투입 자재를 선택해야 합니다.");
            }

            if (input.InputQty <= 0)
            {
                throw new ArgumentException("투입수량은 0보다 커야 합니다.");
            }

            _materialInputRepository.Insert(input);
        }
    }
}