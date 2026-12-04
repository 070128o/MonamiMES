# MES v2 시작 및 코드 읽기 가이드

설치와 DDL 실행, 업무 규칙은 `README.md`를 보세요. 이 문서는 **실행 확인 순서**와 **코드를 읽는 순서**를 다룹니다.

## 1. 한 바퀴 실행해 보기

1. 마스터 등록: 공정 → 설비 → 품목 → 불량유형 → BOM → 품목별 공정순서
2. 구매발주 → 구매입고: LOT `RM-YYYYMMDD-NNN` 확인
3. 수주 10개 등록: 작업지시가 공정 수만큼 생기는지 확인
4. 중간공정 실적: 6개 등록(진행) → 4개 추가(완료), LOT 수량 누적 확인
5. 최종공정 실적: 10개
6. 불량 등록 1개: LOT 9, 작업지시가 진행으로 돌아가는지 확인
7. 출하: 재고보다 많이 입력하면 거부, 일부 출하는 수주 유지
8. LOT 조회로 LOT 번호 검색

## 2. 코드 읽는 순서

한 기능을 `UI → Service → Repository → SQL` 순서로 따라갑니다.

| 순서 | 주제 | 시작 파일 | 살펴볼 점 |
|---|---|---|---|
| 1 | 기본 CRUD | `FormProcessMaster` → `ProcessMasterService` → `ProcessMasterRepository` | 계층별 역할, 파라미터 바인딩 |
| 2 | 코드와 표시명 분리 | `ItemTypeCode`, `ProcessTypeCode` | `DisplayMember`/`ValueMember` |
| 3 | 목록 편집 후 일괄 저장 | `FormItemRouting` → `ItemRoutingService` → `ItemRoutingRepository` | 교체 저장 |
| 4 | 트랜잭션 입문 | `PurchaseReceivingRepository` | 상태 변경 + LOT + 입고, 중복 방지 |
| 5 | 채번과 자동 생성 | `SalesOrderMasterRepository.InsertWithWorkOrders` | `UPDLOCK, HOLDLOCK` |
| 6 | 공통 트랜잭션 | `DbTransactionRunner`, `ProductionSql` | Commit/Rollback, LOT 누적 |
| 7 | 되돌리는 처리 | `DefectRecordRepository` | LOT 차감, 상태 복귀 |
| 8 | 재고 검증 | `SalesShippingRepository` | 잠금 후 계산 |
| 9 | 연쇄 취소 | `WorkOrderMasterRepository.Cancel` | 취소 가능 조건 |

## 3. 읽으면서 확인할 질문

- 이 검증은 왜 Service가 아니라 트랜잭션 안에 있는가?
- 두 사용자가 동시에 수주를 저장하면 번호는 어떻게 되는가?
- 중간에 예외가 나면 어떤 데이터가 되돌려지는가?
- `ArgumentException`과 `Exception`은 화면에서 어떻게 다르게 보이는가?

## 4. 자주 겪는 문제

| 증상 | 확인할 것 |
|---|---|
| 수주 저장 거부 | 품목별 공정순서, 공정 사용여부, 마지막 공정이 조립/검사인지 |
| 설비 콤보가 비어 있음 | 해당 공정에 등록된 설비 |
| 불량유형 콤보가 비어 있음 | 같은 공정구분의 불량유형 |
| 새 마스터가 콤보에 없음 | 화면을 닫았다 다시 열기 |
| `SoId` 등 열 이름 오류 | `16_v2고도화_DDL.sql` 실행 여부 |
