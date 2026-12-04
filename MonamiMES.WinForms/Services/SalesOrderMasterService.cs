using System;
using System.Collections.Generic;
using MonamiMes.WinForms.Models;
using MonamiMes.WinForms.Repositories;

namespace MonamiMes.WinForms.Services
{
    /// <summary>
    /// SalesOrderMaster에 대한 비즈니스 유효성 검증 및 흐름 제어를 담당하는 Service 클래스
    /// </summary>
    public class SalesOrderMasterService
    {
        private readonly SalesOrderMasterRepository _salesOrderMasterRepository;

        public SalesOrderMasterService()
        {
            _salesOrderMasterRepository = new SalesOrderMasterRepository();
        }

        public List<SalesOrderMasterDto> GetSalesOrderList()
        {
            return _salesOrderMasterRepository.GetAll();
        }

        public List<ItemMasterDto> GetFinishedItemListForCombo()
        {
            return _salesOrderMasterRepository.GetFinishedItemList();
        }

        public (string SoNo, int WorkOrderCount) RegisterSalesOrder(SalesOrderMasterDto so)
        {
            if (so.ItemId <= 0)
            {
                throw new ArgumentException("수주할 완제품을 선택해야 합니다.");
            }

            if (so.OrderQty <= 0)
            {
                throw new ArgumentException("수주수량은 0보다 커야 합니다.");
            }

            if (so.DueDate.Date < DateTime.Today)
            {
                throw new ArgumentException("납품예정일은 오늘 이후 날짜여야 합니다.");
            }

            // 수주번호는 Repository 트랜잭션에서 자동 채번
            return _salesOrderMasterRepository.InsertWithWorkOrders(so);
        }
    }
}
