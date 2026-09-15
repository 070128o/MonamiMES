-- LOT 마스터 테이블 (LotMaster)
--    생산 묶음(LOT) 단위 정보를 관리
USE MonamiMesDb;
GO

IF OBJECT_ID('dbo.LotMaster', 'U') IS NOT NULL
    DROP TABLE dbo.LotMaster;
GO

CREATE TABLE dbo.LotMaster
(
    LotId           INT IDENTITY(1,1)      NOT NULL,   -- LOT 고유 ID (PK)
    LotNo           NVARCHAR(30)            NOT NULL,   -- LOT 번호 ex) 'LOT-20260915-001'
    ItemId          INT                     NOT NULL,   -- 이 LOT의 대상 품목 (FK -> ItemMaster)
    LotQty          INT                     NOT NULL,   -- LOT 생성수량 (양품수량, EA)
    CreatedDate     DATETIME                NOT NULL DEFAULT(GETDATE()), -- LOT 생성일시
    CONSTRAINT PK_LotMaster PRIMARY KEY CLUSTERED (LotId ASC),
    CONSTRAINT UQ_LotMaster_LotNo UNIQUE (LotNo),
    CONSTRAINT FK_LotMaster_ItemMaster FOREIGN KEY (ItemId)
        REFERENCES dbo.ItemMaster (ItemId),
    CONSTRAINT CK_LotMaster_LotQty CHECK (LotQty >= 0)
);
GO

-- 사출실적 테이블 (InjectionResult)
--    사출공정에서의 생산 실적(투입수량/양품수량/불량수량)을 기록
IF OBJECT_ID('dbo.InjectionResult', 'U') IS NOT NULL
    DROP TABLE dbo.InjectionResult;
GO

CREATE TABLE dbo.InjectionResult
(
    ResultId        INT IDENTITY(1,1)      NOT NULL,   -- 실적 고유 ID (PK)
    WorkOrderId     INT                     NOT NULL,   -- 대상 작업지시 (FK -> WorkOrderMaster)
    ProcessId       INT                     NOT NULL,   -- 실적이 발생한 공정 (FK -> ProcessMaster)
    EquipmentId     INT                     NOT NULL,   -- 실적이 발생한 설비 (FK -> EquipmentMaster)
    LotId           INT                     NOT NULL,   -- 생성된 LOT (FK -> LotMaster)
    InputQty        INT                     NOT NULL,   -- 투입수량 (원자재/반제품 투입량, EA)
    GoodQty         INT                     NOT NULL,   -- 양품수량 (EA)
    DefectQty       INT                     NOT NULL DEFAULT(0), -- 불량수량 (EA)
    DefectTypeId    INT                     NULL,       -- 주요 불량유형 (FK -> DefectTypeMaster, 불량 없으면 NULL)
    ResultDate      DATETIME                NOT NULL DEFAULT(GETDATE()), -- 실적 등록일시
    CONSTRAINT PK_InjectionResult PRIMARY KEY CLUSTERED (ResultId ASC),
    CONSTRAINT FK_InjectionResult_WorkOrderMaster FOREIGN KEY (WorkOrderId)
        REFERENCES dbo.WorkOrderMaster (WorkOrderId),
    CONSTRAINT FK_InjectionResult_ProcessMaster FOREIGN KEY (ProcessId)
        REFERENCES dbo.ProcessMaster (ProcessId),
    CONSTRAINT FK_InjectionResult_EquipmentMaster FOREIGN KEY (EquipmentId)
        REFERENCES dbo.EquipmentMaster (EquipmentId),
    CONSTRAINT FK_InjectionResult_LotMaster FOREIGN KEY (LotId)
        REFERENCES dbo.LotMaster (LotId),
    CONSTRAINT FK_InjectionResult_DefectTypeMaster FOREIGN KEY (DefectTypeId)
        REFERENCES dbo.DefectTypeMaster (DefectTypeId),
    CONSTRAINT CK_InjectionResult_InputQty CHECK (InputQty > 0),
    CONSTRAINT CK_InjectionResult_GoodQty CHECK (GoodQty >= 0),
    CONSTRAINT CK_InjectionResult_DefectQty CHECK (DefectQty >= 0),
    CONSTRAINT CK_InjectionResult_QtyBalance CHECK (GoodQty + DefectQty <= InputQty)
);
GO