using System;
using System.Collections.Generic;
using MonamiMes.WinForms.Models;
using MonamiMes.WinForms.Repositories;

namespace MonamiMes.WinForms.Services
{
    /// <summary>
    /// PurchaseOrderMaster에 대한 비즈니스 유효성 검증 및 흐름 제어를 담당하는 Service 클래스
    /// </summary>
    public class PurchaseOrderMasterService
    {
        private readonly PurchaseOrderMasterRepository _purchaseOrderMasterRepository;

        public PurchaseOrderMasterService()
        {
            _purchaseOrderMasterRepository = new PurchaseOrderMasterRepository();
        }

        public List<PurchaseOrderMasterDto> GetPurchaseOrderList()
        {
            return _purchaseOrderMasterRepository.GetAll();
        }

        public List<ItemMasterDto> GetRawItemListForCombo()
        {
            return _purchaseOrderMasterRepository.GetRawItemList();
        }

        /// <summary>
        /// 새로운 구매발주를 등록합니다.
        /// </summary>
        public void RegisterPurchaseOrder(PurchaseOrderMasterDto po)
        {
            if (string.IsNullOrWhiteSpace(po.PoNo))
            {
                throw new ArgumentException("발주번호는 필수 입력 항목입니다.");
            }

            if (po.ItemId <= 0)
            {
                throw new ArgumentException("발주할 원자재를 선택해야 합니다.");
            }

            if (po.OrderQty <= 0)
            {
                throw new ArgumentException("발주수량은 0보다 커야 합니다.");
            }

            if (po.ExpectedDate.Date < DateTime.Today)
            {
                throw new ArgumentException("입고예정일은 오늘 이후 날짜여야 합니다.");
            }

            bool isDuplicate = _purchaseOrderMasterRepository.ExistsByPoNo(po.PoNo);

            if (isDuplicate)
            {
                throw new ArgumentException($"이미 존재하는 발주번호입니다. (발주번호: {po.PoNo})");
            }

            po.PoStatus = "WAIT";
            _purchaseOrderMasterRepository.Insert(po);
        }
    }
}