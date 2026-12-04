using System;
using System.Collections.Generic;
using MonamiMes.WinForms.Models;
using MonamiMes.WinForms.Repositories;

namespace MonamiMes.WinForms.Services
{
    /// <summary>
    /// SalesShipping에 대한 비즈니스 유효성 검증 및 흐름 제어를 담당하는 Service 클래스
    /// </summary>
    public class SalesShippingService
    {
        private readonly SalesShippingRepository _salesShippingRepository;

        public SalesShippingService()
        {
            _salesShippingRepository = new SalesShippingRepository();
        }

        public List<SalesShippingDto> GetShippingList()
        {
            return _salesShippingRepository.GetAll();
        }

        public List<ShippableSoDto> GetWaitingSoListForCombo()
        {
            return _salesShippingRepository.GetWaitingSoList();
        }

        /// <summary>
        /// 새로운 출하를 등록합니다. 등록 전 필수값 검증, 출하수량이 수주수량을
        /// 초과하지 않는지 검증합니다.
        /// </summary>
        public int RegisterShipping(SalesShippingDto shipping)
        {
            if (shipping.SoId <= 0)
            {
                throw new ArgumentException("출하할 수주를 선택해야 합니다.");
            }

            if (shipping.ShippedQty <= 0)
            {
                throw new ArgumentException("출하수량은 0보다 커야 합니다.");
            }

            // 수주 잔량/재고 검증은 Repository 트랜잭션 안에서 잠금 후 수행
            return _salesShippingRepository.RegisterShipping(shipping);
        }
    }
}
