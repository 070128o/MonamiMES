using System;
using System.Collections.Generic;
using System.Linq;
using MonamiMes.WinForms.Models;
using MonamiMes.WinForms.Repositories;

namespace MonamiMes.WinForms.Services
{
    /// <summary>
    /// ItemBOM에 대한 비즈니스 유효성 검증 및 흐름 제어를 담당하는 Service 클래스
    /// UI 레이어는 DB를 직접 다루지 않고, 반드시 이 Service를 통해서만 데이터를 처리
    /// </summary>
    public class ItemBOMService
    {
        private readonly ItemBOMRepository _itemBOMRepository;

        public ItemBOMService()
        {
            _itemBOMRepository = new ItemBOMRepository();
        }

        /// <summary>
        /// 사용 중인 BOM 전체 목록을 조회합니다. (상위/구성 품목 정보 포함)
        /// </summary>
        public List<ItemBOMDto> GetItemBOMList()
        {
            return _itemBOMRepository.GetAll();
        }

        /// <summary>
        /// 상위품목 콤보박스용 목록(완제품만)을 조회합니다.
        /// </summary>
        public List<ItemMasterDto> GetParentItemListForCombo()
        {
            return _itemBOMRepository.GetFinishedItemList();
        }

        /// <summary>
        /// 구성품목 콤보박스용 목록(원자재/반제품만)을 조회합니다.
        /// </summary>
        public List<ItemMasterDto> GetItemListForCombo()
        {
            return _itemBOMRepository.GetActiveItemList()
                .Where(item => IsComponentType(item.ItemType))
                .ToList();
        }

        /// <summary>
        /// 구성품목(부품)으로 쓸 수 있는 품목구분인지 확인합니다.
        /// </summary>
        private static bool IsComponentType(string itemType)
        {
            return itemType == ItemTypeCode.Raw || itemType == ItemTypeCode.Semi;
        }

        /// <summary>
        /// 새로운 BOM 항목을 등록합니다. 등록 전 필수값 검증, 상위품목 구분 검증,
        /// 자기참조 방지 검증, 소요량 검증, 중복 검증을 수행합니다.
        /// </summary>
        /// <exception cref="ArgumentException">품목이 선택되지 않았거나, 상위품목이 완제품이 아니거나, 구성품목이 원자재/반제품이 아니거나, 상위/구성 품목이 동일하거나, 소요량이 0 이하이거나, 이미 등록된 조합인 경우</exception>
        public void RegisterItemBOM(ItemBOMDto bom)
        {
            // 1. 상위품목/구성품목 선택 여부 검증
            if (bom.ParentItemId <= 0)
            {
                throw new ArgumentException("상위품목(완제품)을 선택해야 합니다.");
            }

            if (bom.ChildItemId <= 0)
            {
                throw new ArgumentException("구성품목(반제품/원자재)을 선택해야 합니다.");
            }

            // 2. 상위품목이 사용 중인 완제품인지 검증
            if (!_itemBOMRepository.GetFinishedItemList().Any(item => item.ItemId == bom.ParentItemId))
            {
                throw new ArgumentException("상위품목은 완제품만 선택할 수 있습니다.");
            }

            // 3. 자기참조 방지 검증
            if (bom.ParentItemId == bom.ChildItemId)
            {
                throw new ArgumentException("상위품목과 구성품목은 동일할 수 없습니다.");
            }

            // 4. 구성품목이 사용 중인 원자재/반제품인지 검증
            if (!GetItemListForCombo().Any(item => item.ItemId == bom.ChildItemId))
            {
                throw new ArgumentException("구성품목은 원자재 또는 반제품만 선택할 수 있습니다.");
            }

            // 5. 소요량 검증
            if (bom.RequiredQty <= 0)
            {
                throw new ArgumentException("소요량은 0보다 커야 합니다.");
            }

            // 6. 중복 등록 검증
            if (_itemBOMRepository.ExistsByParentAndChild(bom.ParentItemId, bom.ChildItemId))
            {
                throw new ArgumentException("이미 등록된 상위품목-구성품목 조합입니다.");
            }

            _itemBOMRepository.Insert(bom);
        }

        /// <summary>
        /// 기존 BOM의 소요량/사용여부를 수정합니다. 상위품목과 구성품목은 변경할 수 없습니다.
        /// </summary>
        /// <exception cref="ArgumentException">수정 대상이 선택되지 않았거나, 소요량이 올바르지 않은 경우</exception>
        public void UpdateItemBOM(ItemBOMDto bom)
        {
            if (bom.BomId <= 0)
            {
                throw new ArgumentException("수정할 BOM을 목록에서 선택해주세요.");
            }

            if (bom.RequiredQty <= 0)
            {
                throw new ArgumentException("소요량은 0보다 커야 합니다.");
            }

            _itemBOMRepository.Update(bom);
        }
    }
}
