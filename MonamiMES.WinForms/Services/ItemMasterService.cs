using System;
using System.Collections.Generic;
using MonamiMes.WinForms.Models;
using MonamiMes.WinForms.Repositories;

namespace MonamiMes.WinForms.Services
{
    ///<summary>
    ///ItemMaster에 대한 비즈니스 유효성 검증 및 흐름 제어를 담당하는 클레스
    ///UI 레이어는 DB를 직접 다루지 않고 반드시 이 Service룰 통해 데이터를 처리
    /// </summary>
    public class ItemMasterService
    {
        private readonly ItemMasterRepository _itemMasterRepository;

        public ItemMasterService()
        {
            _itemMasterRepository = new ItemMasterRepository();
        }

        ///<summary>
        ///사용 중인 품목 전체 목록울 조회
        /// </summary>
        public List<ItemMasterDto> GetItemMasterList()
        {
            return _itemMasterRepository.GetAll();
        }

        ///<summary>
        ///새로운 품목을 등록합니다. 등록 전 필수값 검증, 품목구분 유효성 검증, 중복 검증을 수행
        /// </summary>
        ///<exception cref="ArgumentException">필수값이 비어있거나,ItemType이 유효하지 않거나, 이미 존재하는 품목코드인 경우 </exception>
        public void RegisterItemMaster(ItemMasterDto item)
        {
            ValidateCommon(item);

            //중복 등록 검증(품목코드 중복 여부)
            bool isDuplicate = _itemMasterRepository.ExistsByItemCode(item.ItemCode);

            if (isDuplicate)
            {
                throw new ArgumentException($"이미 존재하는 품목코드 입니다. (품목코드: {item.ItemCode})");
            }

            //검증 통과시 등록 실행
            _itemMasterRepository.Insert(item);
        }

        /// <summary>
        /// 기존 품목을 수정합니다. 다른 데이터에서 사용 중인 품목은 품목구분을 바꿀 수 없습니다.
        /// </summary>
        /// <exception cref="ArgumentException">필수값이 비어있거나, 수정 대상이 없거나, 사용 중인 품목의 구분을 바꾸려는 경우</exception>
        public void UpdateItemMaster(ItemMasterDto item)
        {
            if (item.ItemId <= 0)
            {
                throw new ArgumentException("수정할 품목을 목록에서 선택해주세요.");
            }

            ValidateCommon(item);

            string? currentType = _itemMasterRepository.GetItemType(item.ItemId);

            if (currentType == null)
            {
                throw new ArgumentException("수정할 품목을 찾을 수 없습니다. 목록을 다시 조회해주세요.");
            }

            if (currentType != item.ItemType && _itemMasterRepository.IsItemReferenced(item.ItemId))
            {
                throw new ArgumentException(
                    "BOM, 발주, 수주, 작업지시, LOT 등에서 사용 중인 품목은 품목구분을 변경할 수 없습니다.");
            }

            _itemMasterRepository.Update(item);
        }

        /// <summary>
        /// 등록/수정 공통 입력값 검증
        /// </summary>
        private static void ValidateCommon(ItemMasterDto item)
        {
            if (string.IsNullOrWhiteSpace(item.ItemCode))
            {
                throw new ArgumentException("품목코드는 필수 입력 항목입니다.");
            }

            if (string.IsNullOrWhiteSpace(item.ItemName))
            {
                throw new ArgumentException("품목명은 필수 입력 항목입니다.");
            }

            if (!ItemTypeCode.IsValid(item.ItemType))
            {
                throw new ArgumentException("품목구분은 원자재, 반제품, 완제품 중 하나여야 합니다.");
            }

            if (string.IsNullOrWhiteSpace(item.Unit))
            {
                throw new ArgumentException("수량단위는 필수 입력 항목입니다.");
            }

            if (item.SafetyStock < 0)
            {
                throw new ArgumentException("안전재고 수량은 0 이상이어야 합니다.");
            }
        }
    }
}
