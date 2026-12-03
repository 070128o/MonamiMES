-- v2 고도화 변경 스크립트 (기존 데이터 유지, 반복 실행 가능)
--    01~15번 실행 이후에 실행. 기존 테이블은 DROP하지 않고 ALTER만 수행
USE MonamiMesDb;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON; -- 필터 인덱스 생성에 필요
GO

-- 1. 품목별 공정순서 (ItemRouting)
IF OBJECT_ID('dbo.ItemRouting', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.ItemRouting
    (
        ItemRoutingId   INT IDENTITY(1,1)   NOT NULL,
        ItemId          INT                 NOT NULL,   -- 완제품 (FK -> ItemMaster)
        ProcessSeq      INT                 NOT NULL,   -- 공정 순서 ex) 1, 2, 3
        ProcessId       INT                 NOT NULL,   -- 공정 (FK -> ProcessMaster)
        UseYn           CHAR(1)             NOT NULL DEFAULT('Y'),
        CreatedDate     DATETIME            NOT NULL DEFAULT(GETDATE()),
        CONSTRAINT PK_ItemRouting PRIMARY KEY CLUSTERED (ItemRoutingId ASC),
        CONSTRAINT UQ_ItemRouting_Item_Seq UNIQUE (ItemId, ProcessSeq),
        CONSTRAINT FK_ItemRouting_ItemMaster FOREIGN KEY (ItemId)
            REFERENCES dbo.ItemMaster (ItemId),
        CONSTRAINT FK_ItemRouting_ProcessMaster FOREIGN KEY (ProcessId)
            REFERENCES dbo.ProcessMaster (ProcessId),
        CONSTRAINT CK_ItemRouting_ProcessSeq CHECK (ProcessSeq BETWEEN 1 AND 999)
    );
END
GO

-- 2. 작업지시에 수주/공정 연결 (기존 수동 작업지시는 NULL)
IF COL_LENGTH('dbo.WorkOrderMaster', 'SoId') IS NULL
    ALTER TABLE dbo.WorkOrderMaster ADD SoId INT NULL, ProcessId INT NULL, ProcessSeq INT NULL;
GO

IF OBJECT_ID('dbo.FK_WorkOrderMaster_SalesOrderMaster', 'F') IS NULL
    ALTER TABLE dbo.WorkOrderMaster ADD CONSTRAINT FK_WorkOrderMaster_SalesOrderMaster
        FOREIGN KEY (SoId) REFERENCES dbo.SalesOrderMaster (SoId);

IF OBJECT_ID('dbo.FK_WorkOrderMaster_ProcessMaster', 'F') IS NULL
    ALTER TABLE dbo.WorkOrderMaster ADD CONSTRAINT FK_WorkOrderMaster_ProcessMaster
        FOREIGN KEY (ProcessId) REFERENCES dbo.ProcessMaster (ProcessId);

IF OBJECT_ID('dbo.CK_WorkOrderMaster_SoProcess', 'C') IS NULL
    ALTER TABLE dbo.WorkOrderMaster ADD CONSTRAINT CK_WorkOrderMaster_SoProcess CHECK
    (
        (SoId IS NULL AND ProcessId IS NULL AND ProcessSeq IS NULL)
        OR (SoId IS NOT NULL AND ProcessId IS NOT NULL AND ProcessSeq IS NOT NULL
            AND ProcessSeq BETWEEN 1 AND 999)
    );
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE name = 'UQ_WorkOrderMaster_So_Seq'
                 AND object_id = OBJECT_ID('dbo.WorkOrderMaster'))
    CREATE UNIQUE INDEX UQ_WorkOrderMaster_So_Seq
        ON dbo.WorkOrderMaster (SoId, ProcessSeq) WHERE SoId IS NOT NULL;
GO

-- 3. 구매입고에 원자재 LOT 연결 (기존 입고 건은 NULL)
IF COL_LENGTH('dbo.PurchaseReceiving', 'LotId') IS NULL
    ALTER TABLE dbo.PurchaseReceiving ADD LotId INT NULL;
GO

IF OBJECT_ID('dbo.FK_PurchaseReceiving_LotMaster', 'F') IS NULL
    ALTER TABLE dbo.PurchaseReceiving ADD CONSTRAINT FK_PurchaseReceiving_LotMaster
        FOREIGN KEY (LotId) REFERENCES dbo.LotMaster (LotId);
GO

-- 4. 실적 등록 후 불량 등록 이력 (DefectRecord)
IF OBJECT_ID('dbo.DefectRecord', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.DefectRecord
    (
        DefectRecordId  INT IDENTITY(1,1)   NOT NULL,
        WorkOrderId     INT                 NOT NULL,   -- 실적이 있는 작업지시
        DefectTypeId    INT                 NOT NULL,
        DefectQty       INT                 NOT NULL,
        CreatedDate     DATETIME            NOT NULL DEFAULT(GETDATE()),
        CONSTRAINT PK_DefectRecord PRIMARY KEY CLUSTERED (DefectRecordId ASC),
        CONSTRAINT FK_DefectRecord_WorkOrderMaster FOREIGN KEY (WorkOrderId)
            REFERENCES dbo.WorkOrderMaster (WorkOrderId),
        CONSTRAINT FK_DefectRecord_DefectTypeMaster FOREIGN KEY (DefectTypeId)
            REFERENCES dbo.DefectTypeMaster (DefectTypeId),
        CONSTRAINT CK_DefectRecord_DefectQty CHECK (DefectQty > 0)
    );
END
GO

-- 5. 품목구분: DB 값(RAW/SEMI/FINISHED)은 유지하고 화면에서만 한국어로 표시하므로 변경 없음