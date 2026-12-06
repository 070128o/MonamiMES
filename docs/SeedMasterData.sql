-- SeedMasterData.sql : 모나미153 볼펜 기준정보 예시 데이터
-- ResetData.sql 실행 후 1회 실행
USE MonamiMesDb;
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;

IF EXISTS (SELECT 1 FROM dbo.ItemMaster) OR EXISTS (SELECT 1 FROM dbo.ProcessMaster)
BEGIN
    RAISERROR(N'기존 데이터가 있습니다. ResetData.sql을 먼저 실행하세요.', 16, 1);
    RETURN;
END;

BEGIN TRANSACTION;

-- 1. 공통코드
INSERT INTO dbo.CommonCode (GroupCode, DetailCode, CodeName, SortOrder)
VALUES
    (N'PROC_TYPE', N'INJECTION', N'사출공정', 1),
    (N'PROC_TYPE', N'ASSEMBLY', N'조립/검사공정', 2),
    (N'ITEM_TYPE', N'RAW', N'원자재', 1),
    (N'ITEM_TYPE', N'SEMI', N'반제품', 2),
    (N'ITEM_TYPE', N'FINISHED', N'완제품', 3);

-- 2. 사용자 (비밀번호는 모두 1234, SHA256 해시 저장. 시연용)
INSERT INTO dbo.UserMaster (LoginId, UserName, Password, Department)
VALUES
    (N'admin', N'관리자', N'03ac674216f3e15c761ee1a5e255f067953623c8b388b4459e13f978d7c846f4', N'생산관리팀'),
    (N'kim01', N'김사출', N'03ac674216f3e15c761ee1a5e255f067953623c8b388b4459e13f978d7c846f4', N'사출팀'),
    (N'lee01', N'이조립', N'03ac674216f3e15c761ee1a5e255f067953623c8b388b4459e13f978d7c846f4', N'조립검사팀');

-- 3. LOT유형 / LOT등록유형
INSERT INTO dbo.LotTypeMaster (LotTypeCode, LotTypeName)
VALUES
    (N'LT-RAW', N'원자재 LOT'),
    (N'LT-PRC', N'공정 LOT');

INSERT INTO dbo.LotRegTypeMaster (LotRegTypeCode, LotRegTypeName)
VALUES
    (N'REG-RCV', N'구매입고 자동생성'),
    (N'REG-PRD', N'공정실적 자동생성');

-- 4. 품목
INSERT INTO dbo.ItemMaster (ItemCode, ItemName, ItemType, Unit, SafetyStock)
VALUES
    (N'FG-153-BLK', N'모나미153 볼펜(흑)', N'FINISHED', N'EA', 100),
    (N'FG-153-RED', N'모나미153 볼펜(적)', N'FINISHED', N'EA', 50),
    (N'SF-BARREL', N'볼펜 자루', N'SEMI', N'EA', 500),
    (N'SF-KNOCK', N'노크 버튼', N'SEMI', N'EA', 500),
    (N'SF-TIP', N'선단(앞축)', N'SEMI', N'EA', 500),
    (N'MT-PS', N'폴리스티렌 수지', N'RAW', N'G', 10000),
    (N'MT-SPRING', N'스프링', N'RAW', N'EA', 500),
    (N'MT-REFILL-BLK', N'볼펜심(흑)', N'RAW', N'EA', 500),
    (N'MT-REFILL-RED', N'볼펜심(적)', N'RAW', N'EA', 300);

-- 5. 공정
--    공정구분은 INJECTION/ASSEMBLY 두 가지만 허용되므로 후가공(인쇄)은 INJECTION(부품 가공)으로 분류
INSERT INTO dbo.ProcessMaster (ProcessCode, ProcessName, ProcessType)
VALUES
    (N'INJ-01', N'사출공정', N'INJECTION'),
    (N'PST-01', N'후가공(인쇄)공정', N'INJECTION'),
    (N'ASM-01', N'조립검사공정', N'ASSEMBLY');

-- 6. 설비 (공정코드로 ProcessId를 찾아 연결)
INSERT INTO dbo.EquipmentMaster (EquipmentCode, EquipmentName, ProcessId)
SELECT v.Code, v.Name, p.ProcessId
FROM (VALUES
    (N'INJ-M01', N'사출성형기 1호기', N'INJ-01'),
    (N'INJ-M02', N'사출성형기 2호기', N'INJ-01'),
    (N'PST-M01', N'로고 인쇄기', N'PST-01'),
    (N'ASM-M01', N'자동조립기 1호기', N'ASM-01'),
    (N'ASM-M02', N'필기검사기 1호기', N'ASM-01')
) AS v(Code, Name, ProcessCode)
INNER JOIN dbo.ProcessMaster p ON p.ProcessCode = v.ProcessCode;

-- 7. 불량유형
INSERT INTO dbo.DefectTypeMaster (DefectCode, DefectName, ProcessType)
VALUES
    (N'DEF-SHORT', N'미성형', N'INJECTION'),
    (N'DEF-BURR', N'버(Burr)', N'INJECTION'),
    (N'DEF-PRINT', N'인쇄불량', N'INJECTION'),
    (N'DEF-KNOCK', N'노크 작동불량', N'ASSEMBLY'),
    (N'DEF-INK', N'필기불량', N'ASSEMBLY');

-- 8. BOM (상위=완제품, 구성=원자재/반제품). 적색의 스프링은 화면 등록 테스트용으로 비워 둠
INSERT INTO dbo.ItemBOM (ParentItemId, ChildItemId, RequiredQty)
SELECT p.ItemId, c.ItemId, v.Qty
FROM (VALUES
    (N'FG-153-BLK', N'SF-BARREL', 1),
    (N'FG-153-BLK', N'SF-KNOCK', 1),
    (N'FG-153-BLK', N'SF-TIP', 1),
    (N'FG-153-BLK', N'MT-SPRING', 1),
    (N'FG-153-BLK', N'MT-REFILL-BLK', 1),
    (N'FG-153-RED', N'SF-BARREL', 1),
    (N'FG-153-RED', N'SF-KNOCK', 1),
    (N'FG-153-RED', N'SF-TIP', 1),
    (N'FG-153-RED', N'MT-REFILL-RED', 1)
) AS v(ParentCode, ChildCode, Qty)
INNER JOIN dbo.ItemMaster p ON p.ItemCode = v.ParentCode
INNER JOIN dbo.ItemMaster c ON c.ItemCode = v.ChildCode;

-- 9. 품목별 공정순서 (마지막 = 조립/검사)
INSERT INTO dbo.ItemRouting (ItemId, ProcessSeq, ProcessId)
SELECT i.ItemId, v.Seq, p.ProcessId
FROM (VALUES
    (N'FG-153-BLK', 1, N'INJ-01'),
    (N'FG-153-BLK', 2, N'PST-01'),
    (N'FG-153-BLK', 3, N'ASM-01'),
    (N'FG-153-RED', 1, N'INJ-01'),
    (N'FG-153-RED', 2, N'ASM-01')
) AS v(ItemCode, Seq, ProcessCode)
INNER JOIN dbo.ItemMaster i ON i.ItemCode = v.ItemCode
INNER JOIN dbo.ProcessMaster p ON p.ProcessCode = v.ProcessCode;

COMMIT TRANSACTION;
PRINT N'기준정보 예시 데이터 입력 완료';
GO
