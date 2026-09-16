using System.Collections.Generic;
using MonamiMes.WinForms.Models;
using MonamiMes.WinForms.Repositories;

namespace MonamiMes.WinForms.Services
{
    /// <summary>
    /// LOT 조회에 대한 흐름 제어를 담당하는 Service 클래스입니다.
    /// 조회 전용 기능이라 별도의 등록/검증 로직 없이 Repository 호출만 위임합니다.
    /// </summary>
    public class LotSearchService
    {
        private readonly LotSearchRepository _lotSearchRepository;

        public LotSearchService()
        {
            _lotSearchRepository = new LotSearchRepository();
        }

        /// <summary>
        /// LOT 전체 목록을 조회합니다.
        /// </summary>
        public List<LotMasterDto> GetLotList()
        {
            return _lotSearchRepository.GetAll();
        }

        /// <summary>
        /// LOT번호로 부분 검색합니다. 검색어가 비어있으면 전체 목록을 반환합니다.
        /// </summary>
        public List<LotMasterDto> SearchLot(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return _lotSearchRepository.GetAll();
            }

            return _lotSearchRepository.SearchByLotNo(keyword.Trim());
        }
    }
}