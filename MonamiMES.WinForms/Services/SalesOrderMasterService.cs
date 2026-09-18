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

        public void RegisterSalesOrder(SalesOrderMasterDto so)
        {
            if (string.IsNullOrWhiteSpace(so.SoNo))
            {
                throw new ArgumentException("수주번호는 필수 입력 항목입니다.");
            }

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

            bool isDuplicate = _salesOrderMasterRepository.ExistsBySoNo(so.SoNo);

            if (isDuplicate)
            {
                throw new ArgumentException($"이미 존재하는 수주번호입니다. (수주번호: {so.SoNo})");
            }

            so.SoStatus = "WAIT";
            _salesOrderMasterRepository.Insert(so);
        }
    }
}