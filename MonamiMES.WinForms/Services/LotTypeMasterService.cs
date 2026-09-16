using System;
using System.Collections.Generic;
using MonamiMes.WinForms.Models;
using MonamiMes.WinForms.Repositories;

namespace MonamiMes.WinForms.Services
{
    /// <summary>
    /// LotTypeMaster에 대한 비즈니스 유효성 검증 및 흐름 제어를 담당하는 Service 클래스
    /// </summary>
    public class LotTypeMasterService
    {
        private readonly LotTypeMasterRepository _lotTypeMasterRepository;

        public LotTypeMasterService()
        {
            _lotTypeMasterRepository = new LotTypeMasterRepository();
        }

        public List<LotTypeMasterDto> GetLotTypeMasterList()
        {
            return _lotTypeMasterRepository.GetAll();
        }

        public void RegisterLotTypeMaster(LotTypeMasterDto lotType)
        {
            if (string.IsNullOrWhiteSpace(lotType.LotTypeCode))
            {
                throw new ArgumentException("LOT유형 코드는 필수 입력 항목입니다.");
            }

            if (string.IsNullOrWhiteSpace(lotType.LotTypeName))
            {
                throw new ArgumentException("LOT유형명은 필수 입력 항목입니다.");
            }

            bool isDuplicate = _lotTypeMasterRepository.ExistsByLotTypeCode(lotType.LotTypeCode);

            if (isDuplicate)
            {
                throw new ArgumentException($"이미 존재하는 LOT유형 코드입니다. (코드: {lotType.LotTypeCode})");
            }

            _lotTypeMasterRepository.Insert(lotType);
        }
    }
}