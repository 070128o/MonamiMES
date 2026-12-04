using System;
using System.Collections.Generic;
using MonamiMes.WinForms.Models;
using MonamiMes.WinForms.Repositories;

namespace MonamiMes.WinForms.Services
{
    /// <summary>
    /// PurchaseReceiving에 대한 비즈니스 유효성 검증 및 흐름 제어를 담당하는 Service 클래스
    /// </summary>
    public class PurchaseReceivingService
    {
        private readonly PurchaseReceivingRepository _purchaseReceivingRepository;

        public PurchaseReceivingService()
        {
            _purchaseReceivingRepository = new PurchaseReceivingRepository();
        }

        public List<PurchaseReceivingDto> GetReceivingList()
        {
            return _purchaseReceivingRepository.GetAll();
        }

        public List<PurchaseOrderMasterDto> GetWaitingPoListForCombo()
        {
            return _purchaseReceivingRepository.GetWaitingPoList();
        }

        /// <summary>
        /// 새로운 입고를 등록합니다. 등록 전 필수값 검증, 입고수량이 발주수량을
        /// 초과하지 않는지 검증합니다.
        /// </summary>
        /// <param name="selectedPo">사용자가 선택한 발주 정보 (발주수량 비교용)</param>
        /// <param name="receiving">등록할 입고 정보</param>
        public string RegisterReceiving(PurchaseOrderMasterDto selectedPo, PurchaseReceivingDto receiving)
        {
            if (receiving.PoId <= 0)
            {
                throw new ArgumentException("입고할 발주를 선택해야 합니다.");
            }

            if (receiving.ReceivedQty <= 0)
            {
                throw new ArgumentException("입고수량은 0보다 커야 합니다.");
            }

            // 핵심 비즈니스 규칙: 입고수량은 발주수량을 초과할 수 없음
            // (PurchaseOrderMaster와 PurchaseReceiving은 서로 다른 테이블이라 DB CHECK로는
            //  표현할 수 없으므로, 반드시 Service 레벨에서 검증해야 함)
            if (receiving.ReceivedQty > selectedPo.OrderQty)
            {
                throw new ArgumentException(
                    $"입고수량({receiving.ReceivedQty})은 발주수량({selectedPo.OrderQty})을 초과할 수 없습니다.");
            }

            return _purchaseReceivingRepository.RegisterReceiving(receiving);
        }
    }
}


