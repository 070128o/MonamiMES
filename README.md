# MES

볼펜(모나미153) 생산 공정을 대상으로 한 **제조실행시스템(MES, Manufacturing Execution System)** 데스크톱 애플리케이션입니다.
구매입고(원자재 LOT) → 수주 → 작업지시 자동 생성 → 공정실적/불량 → 출하까지의 데이터 흐름을 하나의 MDI 프로그램에서 등록하고 조회합니다.

| | |
|---|---|
| **UI** | C# / .NET 10 WinForms (MDI) |
| **DB** | Microsoft SQL Server (Windows 통합 인증) |
| **데이터 접근** | ADO.NET (`Microsoft.Data.SqlClient`), Parameterized Query |
| **아키텍처** | 4-Tier: Model(DTO) / Repository / Service / UI |
| **개발 환경** | Windows 11 ARM64 (Apple Silicon UTM VM), Visual Studio, SSMS |

---

## v2 변경 사항

| 구분 | 내용 |
|---|---|
| 품목정보 | 품목구분 한글 표시(원자재/반제품/완제품), 행 선택 후 수정. 품목코드는 수정 불가, 참조 중인 품목은 구분 변경 불가 |
| BOM | 상위품목은 완제품만, 구성품목은 원자재·반제품만 등록 가능. 그리드 컬럼 순서·너비 정리 |
| 공정순서 | **품목별 공정순서** 화면 신설 (`ItemRouting`) |
| 구매입고 | 입고 시 원자재 LOT 자동 생성 (`RM-YYYYMMDD-NNN`), 중복 입고 차단 |
| 영업수주 | 수주번호 자동 채번(`YYYYMMDD-NNN`), 공정순서대로 작업지시 자동 생성 |
| 작업지시 | 수동 등록·진행·완료 버튼 제거. 조회/새로고침/취소만 제공 |
| 공정실적 | 중간공정/최종공정 화면 분리, 공정별 설비·불량유형 필터, LOT 누적 |
| 불량 등록 | **불량 등록** 화면 신설 (`DefectRecord`) |
| 영업출하 | 부분출하 허용, 수주 잔량·완제품 재고 검증 (PDA 출하 동일) |
| 표시 | 공정구분을 모든 입력·조회 화면에서 한글(사출, 조립/검사)로 표시 |

DB에 저장되는 코드값(`RAW/SEMI/FINISHED`, `INJECTION/ASSEMBLY`)은 바뀌지 않았습니다. 공통코드 관리 화면은 코드 자체를 관리하므로 상세코드를 그대로 보여줍니다.

---

## 주요 기능

모든 화면은 `MainMdiForm`의 자식 폼으로 열리며, 이미 열린 화면은 다시 만들지 않고 활성화합니다.

| 메뉴 | 화면 | 설명 |
|---|---|---|
| **기준정보관리** | 공통코드 / 품목정보 / 공정정보 / 설비정보 / 불량유형 / 사용자 / BOM / 품목별 공정순서 | 마스터 데이터 |
| **공정관리** | 작업지시 관리 | 수주에서 생성된 작업지시 조회·취소 |
| | 중간공정 실적 등록 | 최종공정을 제외한 공정의 실적 |
| | 최종공정 실적 등록 | 마지막 공정(조립/검사)의 실적, 완제품 재고 발생 |
| | 불량 등록 | 실적 등록 후 발견한 불량 반영 |
| **LOT관리** | LOT유형 / LOT등록유형 / LOT 조회 | 분류 마스터, LOT번호 부분 검색 |
| **구매관리** | 구매발주 / 구매입고 | 입고 시 원자재 LOT 생성 |
| **영업관리** | 영업수주 / 영업출하 | 수주→작업지시, 재고 검증 출하 |
| **PDA연동** | 원자재투입 / 구매입고 / 출하 | 바코드 스캔을 흉내 낸 간소화 화면 (실제 단말 연동 아님) |

### 업무 흐름

```mermaid
graph LR
    R[품목별 공정순서] --> SO[영업수주]
    SO --> WO[작업지시 자동 생성]
    WO --> M[중간공정 실적] --> F[최종공정 실적]
    F --> D[불량 등록]
    F --> SH[영업출하]
    PO[구매발주] --> RC[구매입고 · 원자재 LOT]
```

### 핵심 비즈니스 규칙

**BOM**
- 상위품목은 완제품만, 구성품목(부품)은 원자재·반제품만 선택하고 저장할 수 있습니다.

**공정순서**
- 완제품 단위로 등록하며, 같은 공정을 중복할 수 없고 마지막 공정은 조립/검사여야 합니다.
- 저장하면 해당 품목의 공정순서를 통째로 교체합니다.

**수주 → 작업지시**
- 작업지시 번호는 `WO-{수주번호}-{PPP}`이며 공정순서마다 1건, 지시수량은 수주수량입니다.
- 공정순서가 없거나 올바르지 않으면 수주 전체가 저장되지 않습니다.
- 작업지시 1건을 취소하면 같은 수주의 전체 작업지시와 수주가 함께 취소됩니다. 원자재 투입·실적·출하가 있으면 취소할 수 없습니다.

**실적 / LOT**
- 공정 LOT 번호는 `{수주번호}-{PPP}` ex) `20261204-001-002`. 같은 작업지시의 실적은 같은 LOT에 누적됩니다.
- 누적 양품 ≥ 지시수량이면 `DONE`, 미만이면 `PROGRESS`.
- 수량 검증: 중간공정 화면은 `양품 + 불량 ≤ 투입`, 최종공정 화면은 `검사 ≤ 투입`, `양품 + 불량 ≤ 검사`.

**불량 등록**
- 실적이 있고 수주가 출하 대기(`WAIT`)인 작업지시만 대상입니다.
- LOT 수량에서 차감하며, 지시수량에 미달하면 `PROGRESS`로 돌아갑니다.
- 최종공정 불량은 완제품 재고를 넘길 수 없습니다.

**출하**
- 출하수량 ≤ 수주 잔량, 출하수량 ≤ 품목 재고.
- 재고 = 최종실적이 있는 LOT 수량 합 − 품목 누적 출하수량 (다른 수주로 생산한 재고도 사용 가능).
- 누적 출하 = 수주수량일 때만 `SHIPPED`.

**기존(v1) 데이터**
- 수주와 연결되지 않은 작업지시는 조회·취소만 가능합니다. 기존 실적·출하는 재고 계산에 포함됩니다.

---

## 아키텍처

```mermaid
graph TD
    UI["UI (WinForms)"] --> SVC["Service (BLL)"] --> REPO["Repository (DAL)"] --> DB[("MonamiMesDb")]
```

| 계층 | 폴더 | 책임 | 하지 않는 일 |
|---|---|---|---|
| Model/DTO | `Models/` | 데이터 객체, 코드 표시명 매핑(`ItemTypeCode`, `ProcessTypeCode`) | DB 접근 |
| Repository | `Repositories/` | SQL, 트랜잭션, 잠금 후 확인이 필요한 검증 | 화면 처리 |
| Service | `Services/` | 필수값·중복·흐름 검증 | SQL 작성 |
| UI | `UI/` | 입력 수집, Service 호출, 알림 | DB 직접 접근 |

- 호출 방향은 `UI → Service → Repository → DB`입니다.
- 업무 검증 오류는 `ArgumentException`(경고창), 시스템 오류는 `Exception`(오류창)으로 구분합니다. 재고·상태처럼 동시 변경에 민감한 검증은 Repository 트랜잭션 안에서 합니다.
- 여러 테이블이 함께 바뀌는 처리는 `SqlTransaction`을 사용합니다 (`DbTransactionRunner`, `ProductionSql`).

### 프로젝트 구조

```
MonamiMES/
 ├─ Database/                  DDL 스크립트 (01 ~ 16)
 └─ MonamiMES.WinForms/
     ├─ Models/
     ├─ Repositories/
     ├─ Services/
     ├─ UI/
     └─ Program.cs
```

---

## 데이터베이스

DB명 `MonamiMesDb`, 총 20개 테이블.

| 모듈 | 테이블 |
|---|---|
| 기준정보 | `CommonCode`, `ItemMaster`, `ProcessMaster`, `EquipmentMaster`, `DefectTypeMaster`, `UserMaster`, `ItemBOM`, `ItemRouting` |
| 공정 | `WorkOrderMaster`, `LotMaster`, `InjectionResult`, `AssemblyResult`, `DefectRecord` |
| LOT | `LotTypeMaster`, `LotRegTypeMaster` |
| 구매 | `PurchaseOrderMaster`, `PurchaseReceiving` |
| 영업 | `SalesOrderMaster`, `SalesShipping` |
| PDA | `MaterialInput` |

v2에서 추가된 관계
- `ItemRouting` → `ItemMaster`, `ProcessMaster`
- `WorkOrderMaster.SoId / ProcessId / ProcessSeq` → 수주·공정 연결 (v1 데이터는 NULL)
- `PurchaseReceiving.LotId` → `LotMaster`
- `DefectRecord` → `WorkOrderMaster`, `DefectTypeMaster`

### DDL 실행 순서

`01_기준정보` → `02_생산정보` → `03_설비정보` → `04_품질정보` → `05_사용자정보` → `06_공정관리` → `07_사출실적` → `08_최종실적` → `09_LOT관리` → `10_BOM` → `11_구매관리` → `12_구매입고` → `13_영업관리` → `14_영업출하` → `15_PDA연동` → **`16_v2고도화_DDL.sql`**

- 01~15는 테이블을 DROP 후 생성하므로 **다시 실행하면 데이터가 삭제됩니다.**
- 16은 기존 데이터를 유지하며 반복 실행할 수 있습니다. v1 DB는 백업 후 16만 실행합니다.
- `02_생산정보_DDL.sql`에는 `USE MonamiMesDb;`가 없으므로 SSMS에서 대상 DB를 확인하고 실행합니다.

---

## 시작하기

1. Visual Studio(.NET 10, `.NET 데스크톱 개발`)와 SQL Server, SSMS를 준비합니다.
2. 위 순서대로 DDL을 실행합니다.
3. `Repositories/DbConfig.cs`의 연결 문자열을 확인합니다.
   `Server=localhost;Database=MonamiMesDb;Integrated Security=True;TrustServerCertificate=True;`
4. `MonamiMES.slnx`를 열고 `Ctrl+Shift+B` 후 `F5`.

### 처음 실행할 때 입력 순서

| 순서 | 화면 | 예시 |
|---|---|---|
| 1 | 공정정보 | `INJ-01 사출1공정 (사출)`, `ASM-01 조립1공정 (조립/검사)` |
| 2 | 설비정보 | 공정마다 설비 1대 이상 |
| 3 | 품목정보 | 완제품 `FG-153-BLK`, 반제품, 원자재 |
| 4 | 불량유형 | `DEF-SCR 스크래치 (사출)`, `DEF-DIM 치수불량 (조립/검사)` |
| 5 | BOM | 상위품목은 완제품, 구성품목은 원자재·반제품 |
| 6 | 품목별 공정순서 | 사출1공정 → 조립1공정 |
| 7 | 구매발주 → 구매입고 | `RM-` LOT 생성 확인 |
| 8 | 영업수주 | 작업지시 자동 생성 확인 |
| 9 | 중간공정 → 최종공정 실적 | 설비·불량유형 필터, LOT 확인 |
| 10 | 불량 등록 | LOT 수량 차감 확인 |
| 11 | 영업출하 → LOT 조회 | 부분출하, `SHIPPED` 확인 |

---

## 코드 컨벤션

- 네임스페이스: `MonamiMes.WinForms.{Models|Repositories|Services|UI}`
- 컨트롤 접두사: `btn`, `txt`, `cmb`, `dgv`, `num`, `chk`, `dtp`, `grp`
- SQL 값은 `SqlCommand.Parameters`로 바인딩
- DB 객체는 `using`으로 해제
- 코드 주석의 예시 표기는 `ex) ...`

## 알려진 제한 사항

- `MaterialInput`에 LOT 연결이 없어 원자재 LOT → 생산 LOT 추적이 이어지지 않습니다.
- 수정 기능이 있는 마스터는 품목정보(와 전체 교체 방식의 공정순서)입니다.
- 수량 컬럼은 `INT`입니다 (BOM 소요량은 소수 가능).
- 로그인·권한이 없고, 비밀번호 해시는 솔트가 없습니다.
- DB 호출은 동기 방식이며 연결 문자열이 코드에 있습니다.
- 콤보박스 데이터는 주로 폼을 열 때 조회합니다. 마스터를 새로 등록했다면 화면을 다시 여세요.
- PDA 화면은 시뮬레이션입니다.

## 개선 로드맵

1. 원자재 투입에 LOT 연결, LOT 정/역방향 추적
2. 나머지 마스터 수정·비활성화
3. 로그인과 권한
4. 연결 문자열 외부화, `async/await`, 인덱스 보강
