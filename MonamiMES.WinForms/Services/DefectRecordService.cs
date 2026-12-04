using System;
using System.Collections.Generic;
using MonamiMes.WinForms.Models;
using MonamiMes.WinForms.Repositories;

namespace MonamiMes.WinForms.Services
{
    public class DefectRecordService
    {
        private readonly DefectRecordRepository _defectRecordRepository = new DefectRecordRepository();
        private readonly WorkOrderQueryRepository _queryRepository = new WorkOrderQueryRepository();

        public List<DefectRecordDto> GetDefectRecordList()
        {
            return _defectRecordRepository.GetAll();
        }

        public List<WorkOrderMasterDto> GetWorkOrderListForCombo()
        {
            return _queryRepository.GetDefectTargets();
        }

        public List<DefectTypeMasterDto> GetDefectTypeListForCombo(string processType)
        {
            return _queryRepository.GetDefectTypeList(processType);
        }

        public void RegisterDefect(DefectRecordDto record)
        {
            if (record.WorkOrderId <= 0)
            {
                throw new ArgumentException("작업지시를 선택해야 합니다.");
            }

            if (record.DefectTypeId <= 0)
            {
                throw new ArgumentException("불량유형을 선택해야 합니다.");
            }

            if (record.DefectQty <= 0)
            {
                throw new ArgumentException("불량수량은 0보다 커야 합니다.");
            }

            _defectRecordRepository.Register(record);
        }
    }
}
