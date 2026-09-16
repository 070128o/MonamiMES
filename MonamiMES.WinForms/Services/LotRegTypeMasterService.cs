using System;
using System.Collections.Generic;
using MonamiMes.WinForms.Models;
using MonamiMes.WinForms.Repositories;

namespace MonamiMes.WinForms.Services
{
    /// <summary>
    /// LotRegTypeMaster에 대한 비즈니스 유효성 검증 및 흐름 제어를 담당하는 Service 클래스
    /// </summary>
    public class LotRegTypeMasterService
    {
        private readonly LotRegTypeMasterRepository _lotRegTypeMasterRepository;

        public LotRegTypeMasterService()
        {
            _lotRegTypeMasterRepository = new LotRegTypeMasterRepository();
        }

        public List<LotRegTypeMasterDto> GetLotRegTypeMasterList()
        {
            return _lotRegTypeMasterRepository.GetAll();
        }

        public void RegisterLotRegTypeMaster(LotRegTypeMasterDto lotRegType)
        {
            if (string.IsNullOrWhiteSpace(lotRegType.LotRegTypeCode))
            {
                throw new ArgumentException("LOT등록유형 코드는 필수 입력 항목입니다.");
            }

            if (string.IsNullOrWhiteSpace(lotRegType.LotRegTypeName))
            {
                throw new ArgumentException("LOT등록유형명은 필수 입력 항목입니다.");
            }

            bool isDuplicate = _lotRegTypeMasterRepository.ExistsByLotRegTypeCode(lotRegType.LotRegTypeCode);

            if (isDuplicate)
            {
                throw new ArgumentException($"이미 존재하는 LOT등록유형 코드입니다. (코드: {lotRegType.LotRegTypeCode})");
            }

            _lotRegTypeMasterRepository.Insert(lotRegType);
        }
    }
}