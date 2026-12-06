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

        /// <summary>
        /// 기존 LOT유형의 LOT유형명/사용여부를 수정합니다. LOT유형 코드는 변경할 수 없습니다.
        /// </summary>
        /// <exception cref="ArgumentException">수정 대상이 선택되지 않았거나 필수값이 비어있는 경우</exception>
        public void UpdateLotTypeMaster(LotTypeMasterDto lotType)
        {
            if (lotType.LotTypeId <= 0)
            {
                throw new ArgumentException("수정할 LOT유형을 목록에서 선택해주세요.");
            }

            if (string.IsNullOrWhiteSpace(lotType.LotTypeName))
            {
                throw new ArgumentException("LOT유형명은 필수 입력 항목입니다.");
            }

            _lotTypeMasterRepository.Update(lotType);
        }
    }
}
