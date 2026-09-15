using System;
using System.Collections.Generic;
using MonamiMes.WinForms.Models;
using MonamiMes.WinForms.Repositories;

namespace MonamiMes.WinForms.Services
{
    /// <summary>
    /// WorkOrderMaster에 대한 비즈니스 유효성 검증 및 흐름 제어를 담당하는 Service 클래스입니다.
    /// UI 레이어는 DB를 직접 다루지 않고, 반드시 이 Service를 통해서만 데이터를 처리합니다.
    /// </summary>
    public class WorkOrderMasterService
    {
        private readonly WorkOrderMasterRepository _workOrderMasterRepository;

        /// <summary>
        /// WorkOrderMaster 테이블의 OrderStatus 컬럼에 허용되는 값 목록입니다. (DB의 CHECK 제약과 동일하게 유지)
        /// </summary>
        private static readonly string[] ValidOrderStatuses = { "WAIT", "PROGRESS", "DONE", "CANCEL" };

        public WorkOrderMasterService()
        {
            _workOrderMasterRepository = new WorkOrderMasterRepository();
        }

        /// <summary>
        /// 작업지시 전체 목록을 조회합니다. (품목코드/품목명 포함)
        /// </summary>
        public List<WorkOrderMasterDto> GetWorkOrderList()
        {
            return _workOrderMasterRepository.GetAll();
        }

        /// <summary>
        /// 작업지시 등록 화면의 품목 선택 콤보박스를 채우기 위한 품목 목록을 조회합니다.
        /// </summary>
        public List<ItemMasterDto> GetItemListForCombo()
        {
            return _workOrderMasterRepository.GetActiveItemList();
        }

        /// <summary>
        /// 새로운 작업지시를 등록합니다. 등록 전 필수값 검증, 품목 선택 검증,
        /// 지시수량 검증, 중복 검증을 수행합니다. 초기 상태는 항상 'WAIT'로 등록됩니다.
        /// </summary>
        /// <exception cref="ArgumentException">필수값이 비어있거나, 품목이 선택되지 않았거나, 수량이 0 이하이거나, 이미 존재하는 작업지시번호인 경우</exception>
        public void RegisterWorkOrder(WorkOrderMasterDto workOrder)
        {
            // 1. 필수 입력값 검증
            if (string.IsNullOrWhiteSpace(workOrder.WorkOrderNo))
            {
                throw new ArgumentException("작업지시번호는 필수 입력 항목입니다.");
            }

            // 2. 품목 선택 여부 검증
            if (workOrder.ItemId <= 0)
            {
                throw new ArgumentException("생산 품목을 선택해야 합니다.");
            }

            // 3. 지시수량 검증 (DB의 CHECK (OrderQty > 0) 제약과 동일한 규칙을 Service 단에서도 미리 검증)
            if (workOrder.OrderQty <= 0)
            {
                throw new ArgumentException("지시수량은 0보다 커야 합니다.");
            }

            // 3-1. 납기일자 검증 (납기일자 선택에서 과거 선택 불가능) 
            if (workOrder.DueDate.Date < DateTime.Today)
            {
                throw new ArgumentException("납기일자는 오늘 이후 날짜여야 합니다.");
            }

            // 4. 중복 등록 검증 (작업지시번호 중복 여부)
            bool isDuplicate = _workOrderMasterRepository.ExistsByWorkOrderNo(workOrder.WorkOrderNo);

            if (isDuplicate)
            {
                throw new ArgumentException($"이미 존재하는 작업지시번호입니다. (지시번호: {workOrder.WorkOrderNo})");
            }

            // 5. 신규 등록 시 초기 상태는 항상 'WAIT'(대기)로 고정
            workOrder.OrderStatus = "WAIT";

            _workOrderMasterRepository.Insert(workOrder);
        }

        /// <summary>
        /// 작업지시의 상태를 변경합니다. 정해진 순서(WAIT→PROGRESS→DONE)를 벗어나는 변경이나,
        /// 이미 완료/취소된 지시의 상태 변경은 차단합니다.
        /// </summary>
        /// <exception cref="ArgumentException">유효하지 않은 상태값이거나, 허용되지 않는 상태 전이인 경우</exception>
        public void ChangeOrderStatus(WorkOrderMasterDto workOrder, string newStatus)
        {
            // 1. 새로운 상태값 자체의 유효성 검증
            if (Array.IndexOf(ValidOrderStatuses, newStatus) < 0)
            {
                throw new ArgumentException("작지상태는 WAIT/PROGRESS/DONE/CANCEL 중 하나여야 합니다.");
            }

            string currentStatus = workOrder.OrderStatus;

            // 2. 이미 완료(DONE) 또는 취소(CANCEL)된 작업지시는 더 이상 상태를 바꿀 수 없음 (최종 상태)
            if (currentStatus == "DONE" || currentStatus == "CANCEL")
            {
                throw new ArgumentException(
                    $"이미 종료된 작업지시(현재 상태: {currentStatus})는 상태를 변경할 수 없습니다.");
            }

            // 3. WAIT(대기) 상태에서는 PROGRESS(진행) 또는 CANCEL(취소)로만 이동 가능
            if (currentStatus == "WAIT" && newStatus != "PROGRESS" && newStatus != "CANCEL")
            {
                throw new ArgumentException("대기 상태에서는 진행 또는 취소로만 변경할 수 있습니다.");
            }

            // 4. PROGRESS(진행) 상태에서는 DONE(완료) 또는 CANCEL(취소)로만 이동 가능
            if (currentStatus == "PROGRESS" && newStatus != "DONE" && newStatus != "CANCEL")
            {
                throw new ArgumentException("진행 상태에서는 완료 또는 취소로만 변경할 수 있습니다.");
            }

            // 5. 검증 통과 시 상태 변경 실행
            _workOrderMasterRepository.UpdateStatus(workOrder.WorkOrderId, newStatus);
        }
    }
}