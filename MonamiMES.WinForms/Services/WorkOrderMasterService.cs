using System;
using System.Collections.Generic;
using MonamiMes.WinForms.Models;
using MonamiMes.WinForms.Repositories;

namespace MonamiMes.WinForms.Services
{
    public class WorkOrderMasterService
    {
        private readonly WorkOrderMasterRepository _workOrderMasterRepository = new WorkOrderMasterRepository();

        public List<WorkOrderMasterDto> GetWorkOrderList()
        {
            return _workOrderMasterRepository.GetAll();
        }

        /// <exception cref="ArgumentException">이미 취소/완료되었거나 사용 이력이 있는 경우</exception>
        public void CancelWorkOrder(WorkOrderMasterDto workOrder)
        {
            if (workOrder.OrderStatus == "DONE" || workOrder.OrderStatus == "CANCEL")
            {
                throw new ArgumentException("완료되었거나 이미 취소된 작업지시는 취소할 수 없습니다.");
            }

            _workOrderMasterRepository.Cancel(workOrder.WorkOrderId);
        }
    }
}
