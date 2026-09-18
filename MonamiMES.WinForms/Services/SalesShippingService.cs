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

        public List<SalesOrderMasterDto> GetWaitingSoListForCombo()
        {
            return _salesShippingRepository.GetWaitingSoList();
        }

        /// <summary>
        /// 새로운 출하를 등록합니다. 등록 전 필수값 검증, 출하수량이 수주수량을
        /// 초과하지 않는지 검증합니다.
        /// </summary>
        public void RegisterShipping(SalesOrderMasterDto selectedSo, SalesShippingDto shipping)
        {
            if (shipping.SoId <= 0)
            {
                throw new ArgumentException("출하할 수주를 선택해야 합니다.");
            }

            if (shipping.ShippedQty <= 0)
            {
                throw new ArgumentException("출하수량은 0보다 커야 합니다.");
            }

            // 서로 다른 테이블(SalesOrderMaster, SalesShipping) 간의 수량 검증이므로
            // DB CHECK 제약으로는 불가능하며, 반드시 Service 레벨에서 검증해야 함
            if (shipping.ShippedQty > selectedSo.OrderQty)
            {
                throw new ArgumentException(
                    $"출하수량({shipping.ShippedQty})은 수주수량({selectedSo.OrderQty})을 초과할 수 없습니다.");
            }

            _salesShippingRepository.RegisterShipping(shipping);
        }
    }
}