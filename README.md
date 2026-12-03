# MES

볼펜(모나미153) 생산 공정을 대상으로 한 **제조실행시스템(MES, Manufacturing Execution System)** 데스크톱 애플리케이션입니다.
작업지시 → 사출 → 조립/검사 → LOT 추적 → 구매/영업(입고·출하)까지, 생산 현장의 데이터 흐름을 하나의 MDI 프로그램에서 등록하고 조회합니다.

| | |
|---|---|
| **UI** | C# / .NET 10 WinForms (MDI) |
| **DB** | Microsoft SQL Server (Windows 통합 인증) |
| **데이터 접근** | ADO.NET (`Microsoft.Data.SqlClient`), Parameterized Query |
| **아키텍처** | 4-Tier — Model(DTO) / Repository / Service / UI |
| **개발 환경** | Windows 11 ARM64 (Apple Silicon UTM VM), Visual Studio, SSMS |

---

## 주요 기능

메뉴는 모두 하나의 부모 창(`MainMdiForm`) 안에서 자식 폼으로 열립니다. 같은 화면을 중복으로 열지 않고, 이미 열려 있으면 활성화합니다.

| 메뉴 | 화면 | 설명 |
|---|---|---|
| **기준정보관리** | 공통코드 / 품목정보 / 공정정보 / 설비정보 / 불량유형 / 사용자 / BOM | 마스터 데이터 등록·조회. 설비는 공정(FK), BOM은 품목끼리의 자기참조 관계 |
| **공정관리** | 작업지시 관리 | 작지 등록, 상태 변경 (대기 → 진행 → 완료 / 취소) |
| | 사출실적 등록 | 투입·양품·불량 수량 등록 + LOT 자동 생성 (트랜잭션) |
| | 조립/검사실적 등록 | 투입 → 검사 → 양품/불량 등록 + 완제품 LOT 생성 (트랜잭션) |
| **LOT관리** | LOT유형 / LOT등록유형 / LOT 조회 | 분류 마스터, LOT번호 부분 검색 |
| **구매관리** | 구매발주 / 구매입고 | 발주 등록, 입고 등록 시 발주상태 자동 전환 (트랜잭션) |
| **영업관리** | 영업수주 / 영업출하 | 수주 등록, 출하 등록 시 수주상태 자동 전환 (트랜잭션) |
| **PDA연동** | 원자재투입 / 구매입고 / 출하 연동 | 바코드 스캔 입력을 시뮬레이션하는 간소화 화면 (실제 단말기 연동은 아님) |

### 핵심 비즈니스 규칙

- **수량 관계 검증**: 사출은 `양품 + 불량 ≤ 투입`, 조립/검사는 `검사 ≤ 투입`, `양품 + 불량 ≤ 검사`
- **상태 전이 제한**: 작업지시는 `WAIT → PROGRESS → DONE`, 완료/취소는 최종 상태
- **다중 테이블 수량 검증**: 입고수량 ≤ 발주수량, 출하수량 ≤ 수주수량 (DB `CHECK`로 표현 불가 → Service에서 검증)
- **이중 방어**: DB `CHECK`/`FK`/`UNIQUE` 제약과 Service 검증을 함께 사용 (DB는 최종 방어선, Service는 사용자 친화적 메시지)
- **트랜잭션**: LOT 생성+실적, 입고+발주상태, 출하+수주상태는 `SqlTransaction`으로 묶어 함께 성공/실패

---

## 아키텍처

```mermaid
graph TD
    UI["UI (WinForms)<br/>이벤트 처리 · 컨트롤 바인딩"]
    SVC["Service (BLL)<br/>검증 · 흐름 제어"]
    REPO["Repository (DAL)<br/>순수 ADO.NET CRUD"]
    DB[("MSSQL<br/>MonamiMesDb")]
    UI --> SVC --> REPO --> DB
```

| 계층 | 폴더 | 책임 | 하지 않는 일 |
|---|---|---|---|
| Model/DTO | `Models/` | 테이블 1:1 매핑 데이터 객체 | 로직 |
| Repository | `Repositories/` | SQL 실행, 트랜잭션 | 비즈니스 판단 |
| Service | `Services/` | 필수값·중복·수량 관계·상태 전이 검증 | SQL 작성 |
| UI | `UI/` | 입력 수집, Service 호출, 알림창 | DB 직접 접근 |

UI는 Repository를 직접 호출하지 않고 항상 `UI → Service → Repository → DB` 순서로만 흐릅니다.
예외는 Service가 `ArgumentException`(입력값 문제)으로, Repository가 일반 `Exception`(시스템 오류)으로 던지고, UI가 둘을 구분해 경고창/오류창으로 안내합니다.

### 프로젝트 구조

```
MonamiMES/
 ├─ Database/                  DDL 스크립트 (01 ~ 15, 번호 순서대로 실행)
 └─ MonamiMES.WinForms/
     ├─ Models/                DTO
     ├─ Repositories/          DbConfig.cs + *Repository.cs
     ├─ Services/              *Service.cs
     ├─ UI/                    Form*.cs, MainMdiForm.cs
     └─ Program.cs
```

---

## 데이터베이스

DB명 `MonamiMesDb`, 총 18개 테이블.

| 모듈 | 테이블 |
|---|---|
| 기준정보 | `CommonCode`, `ItemMaster`, `ProcessMaster`, `EquipmentMaster`, `DefectTypeMaster`, `UserMaster`, `ItemBOM` |
| 공정 | `WorkOrderMaster`, `LotMaster`, `InjectionResult`, `AssemblyResult` |
| LOT | `LotTypeMaster`, `LotRegTypeMaster` |
| 구매 | `PurchaseOrderMaster`, `PurchaseReceiving` |
| 영업 | `SalesOrderMaster`, `SalesShipping` |
| PDA | `MaterialInput` |

```mermaid
erDiagram
    ItemMaster ||--o{ WorkOrderMaster : 생산대상
    ProcessMaster ||--o{ EquipmentMaster : 소속
    WorkOrderMaster ||--o{ InjectionResult : 실적
    WorkOrderMaster ||--o{ AssemblyResult : 실적
    EquipmentMaster ||--o{ InjectionResult : 설비
    LotMaster ||--o{ InjectionResult : 생성LOT
    LotMaster ||--o{ AssemblyResult : 생성LOT
    DefectTypeMaster ||--o{ InjectionResult : 불량유형
    ItemMaster ||--o{ ItemBOM : 상위/구성
    ItemMaster ||--o{ PurchaseOrderMaster : 발주대상
    PurchaseOrderMaster ||--o{ PurchaseReceiving : 입고
    ItemMaster ||--o{ SalesOrderMaster : 수주대상
    SalesOrderMaster ||--o{ SalesShipping : 출하
    WorkOrderMaster ||--o{ MaterialInput : 투입
```

> 다이어그램은 핵심 관계만 표시했습니다. 전체 컬럼과 제약은 `Database/` 스크립트를 참고하세요.

### DDL 실행 순서

| 파일 | 내용 |
|---|---|
| `01_기준정보_DDL.sql` | DB 생성, `CommonCode`, `ItemMaster` |
| `02_생산정보_DDL.sql` | `ProcessMaster` |
| `03_설비정보_DDL.sql` | `EquipmentMaster` |
| `04_품질정보_DDL.sql` | `DefectTypeMaster` |
| `05_사용자정보_DDL.sql` | `UserMaster` |
| `06_공정관리_DDL.sql` | `WorkOrderMaster` |
| `07_사출실적_DDL.sql` | `LotMaster`, `InjectionResult` |
| `08_최종실적_DDL.sql` | `AssemblyResult` |
| `09_LOT관리_DDL.sql` | `LotTypeMaster`, `LotRegTypeMaster` |
| `10_BOM_DDL.sql` | `ItemBOM` |
| `11_구매관리_DDL.sql` | `PurchaseOrderMaster` |
| `12_구매입고_DDL.sql` | `PurchaseReceiving` |
| `13_영업관리_DDL.sql` | `SalesOrderMaster` |
| `14_영업출하_DDL.sql` | `SalesShipping` |
| `15_PDA연동_DDL.sql` | `MaterialInput` |

FK 의존성 때문에 **반드시 번호 순서대로** 실행해야 합니다. 각 스크립트는 `IF OBJECT_ID(...) IS NOT NULL DROP TABLE`로 시작하므로 **재실행하면 해당 테이블의 데이터가 삭제됩니다.**

---

## 시작하기

### 준비물

- Windows 10/11 (x64 또는 ARM64)
- Visual Studio (.NET 10 지원 버전, "`.NET 데스크톱 개발`" 워크로드)
- SQL Server + SSMS

### 1. 데이터베이스 생성

1. SSMS에서 Windows 인증으로 접속
2. `Database/01_기준정보_DDL.sql`부터 `15_PDA연동_DDL.sql`까지 번호 순서대로 실행
3. 개체 탐색기에서 `MonamiMesDb`에 18개 테이블이 생성됐는지 확인

### 2. 연결 문자열 설정

`MonamiMES.WinForms/Repositories/DbConfig.cs`

```csharp
public const string ConnectionString =
    "Server=localhost;Database=MonamiMesDb;Integrated Security=True;TrustServerCertificate=True;";
```

SQL Server가 Named Instance라면 `Server=localhost\SQLEXPRESS`처럼 수정합니다.

### 3. 빌드 & 실행

1. `MonamiMES.slnx` 열기 (NuGet `Microsoft.Data.SqlClient` 자동 복원)
2. `Ctrl+Shift+B` — 오류 0개 확인 (nullable 관련 경고는 동작에 영향 없음)
3. `F5` 실행 → 상단 메뉴에서 화면 선택

### 4. 처음 실행할 때 권장 데이터 입력 순서

화면 간 참조(FK) 때문에 아래 순서로 입력해야 콤보박스가 채워집니다.

| 순서 | 화면 | 예시 |
|---|---|---|
| 1 | 공정정보 | `INJ-01 사출1공정 (INJECTION)`, `ASM-01 조립1공정 (ASSEMBLY)` |
| 2 | 설비정보 | `INJ-M01 사출성형기 1호기 → 사출1공정`, `ASM-M01 조립라인 1호기 → 조립1공정` |
| 3 | 품목정보 | 완제품 `FG-153-BLK`, 반제품(자루/노크/촉), 원자재(스프링/볼펜심) |
| 4 | 불량유형 | `DEF-SCR 스크래치 (INJECTION)`, `DEF-DIM 치수불량 (ASSEMBLY)` |
| 5 | BOM | `FG-153-BLK` 1개 = 부품 5종 각 1개 |
| 6 | 작업지시 | 완제품 대상 지시 등록 |
| 7 | 사출 / 조립·검사 실적 | LOT 자동 생성 확인 → LOT 조회에서 검색 |
| 8 | 구매발주 → 구매입고 | 입고 후 발주상태 `RECEIVED` 확인 |
| 9 | 영업수주 → 영업출하 | 출하 후 수주상태 `SHIPPED` 확인 |

---

## 코드 컨벤션

- 계층/네임스페이스: `MonamiMes.WinForms.{Models|Repositories|Services|UI}`
- 컨트롤 접두사: `btn`(버튼), `txt`(텍스트), `cmb`(콤보), `dgv`(그리드), `num`(숫자), `chk`(체크), `dtp`(날짜), `grp`(그룹박스)
- 모든 SQL은 `SqlCommand.Parameters`로 바인딩 (문자열 결합 금지)
- `SqlConnection`/`SqlCommand`/`SqlDataReader`는 `using`으로 해제
- 재고·LOT·실적처럼 두 테이블 이상이 함께 바뀌는 처리는 `SqlTransaction` 적용
- DTO의 `null` 허용 컬럼은 `string?` / `int?`로 표현
- 코드 주석의 예시 표기는 `ex) ...` 형식

---

## 알려진 제한 사항

1차 핵심 공정 흐름(MVP) 구현 범위로 우선 단순화하여 적용된 사항입니다.

- 마스터 화면은 **등록과 조회만** 지원합니다. 수정/비활성화(`UseYn = 'N'`) 화면은 아직 없습니다. 작업지시 상태 변경만 예외입니다.
- 로그인 화면이 없습니다. `UserMaster`는 SHA256 해시 저장까지만 구현했고, 솔트가 없어 운영용 수준은 아닙니다.
- DB 호출이 모두 동기 방식이라 응답이 느리면 화면이 멈출 수 있습니다.
- 연결 문자열이 코드에 하드코딩되어 있습니다.
- 콤보박스 데이터는 폼이 열릴 때 한 번만 조회됩니다. 마스터를 새로 등록했다면 해당 화면을 닫았다 다시 열어야 반영됩니다.
- 인덱스(Non-Clustered)와 감사 컬럼(`CreatedBy` 등)이 없습니다.
- Repository 간 콤보박스용 조회 메서드가 일부 중복되어 있습니다.
- PDA 연동 화면은 하드웨어 연동이 아니라 기존 Service를 재사용하는 시뮬레이션입니다.

## 개선 로드맵

1. 마스터 수정/비활성화 기능
2. 설비 콤보박스의 공정별 필터링 검증, 중복 조회 메서드 정리
3. 트랜잭션 `Rollback` 2차 예외 방어
4. 연결 문자열 외부 설정 분리, `async/await` 전환
5. 명시적 `SqlDbType` 바인딩, 인덱스·`CHECK` 제약 보강
6. 로그인 화면과 권한 처리, LOT 정/역방향 추적
