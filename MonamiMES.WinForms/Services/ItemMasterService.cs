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

        ///<summary>
        ///ItemMaser 테이블의 ItmeType 컬럼에 허용되는 값 목록. (Db의 CHECK 제약과 동일하게 유지
        /// </summary>
        private static readonly string[] ValidItemTypes = { "RAW", "SEMI", "FINISHED" };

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
            //필수 입력값 검증
            if (string.IsNullOrWhiteSpace(item.ItemCode))
            {
                throw new ArgumentException("품목코드는 필수 입력 항목입니다");
            }

            if (string.IsNullOrWhiteSpace(item.ItemName))
            {
                throw new ArgumentException("품목명은 필수 입력 항목입니다.");
            }

            //품목구분 유효성 검증, DB CHECK 제약과 동일한 규칙을 Service 단에서도 미리 적용
            if (Array.IndexOf(ValidItemTypes, item.ItemType) < 0)
            {
                throw new ArgumentException(
                    "품목 구분은 RAE(원자재), SEMI(반제품), FINISHED(완제품) 중 하나여야 합니다");
            }
            
            //안전재고는 음수 불가능
            if (item.SafetyStock < 0)
            {
                throw new ArgumentException("안전재고 수량은 0 이상이어야 합니다.");
            }

            //중복 등록 검증(품목코드 중복 여부)
            bool isDuplicate = _itemMasterRepository.ExistsByItemCode(item.ItemCode);

            if (isDuplicate)
            {
                throw new ArgumentException($"이미 존재하는 품목코드 입니다. (품목코드: {item.ItemCode})");
            }

            //검증 통과시 등록 실행
            _itemMasterRepository.Insert(item);
        }
    }
}