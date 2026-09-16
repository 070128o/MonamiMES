-- 조립/검사 실적 테이블 (AssemblyResult)
--    최종공정(조립+검사)에서의 생산 실적을 기록
USE MonamiMesDb;
GO

IF OBJECT_ID('dbo.AssemblyResult', 'U') IS NOT NULL
    DROP TABLE dbo.AssemblyResult;
GO

CREATE TABLE dbo.AssemblyResult
(
    ResultId        INT IDENTITY(1,1)      NOT NULL,   -- 실적 고유 ID (PK)
    WorkOrderId     INT                     NOT NULL,   -- 대상 작업지시 (FK -> WorkOrderMaster)
    ProcessId       INT                     NOT NULL,   -- 실적이 발생한 공정 (FK -> ProcessMaster)
    EquipmentId     INT                     NOT NULL,   -- 실적이 발생한 설비 (FK -> EquipmentMaster)
    LotId           INT                     NOT NULL,   -- 생성된 LOT (완제품, FK -> LotMaster)
    InputQty        INT                     NOT NULL,   -- 투입수량 (반제품 투입량, EA)
    InspectQty      INT                     NOT NULL,   -- 검사수량 (노크작동+잉크디스펜싱 검사를 거친 수량, EA)
    GoodQty         INT                     NOT NULL,   -- 양품수량 (EA)
    DefectQty       INT                     NOT NULL DEFAULT(0), -- 불량수량 (EA)
    DefectTypeId    INT                     NULL,       -- 주요 불량유형 (FK -> DefectTypeMaster, 불량 없으면 NULL)
    ResultDate      DATETIME                NOT NULL DEFAULT(GETDATE()), -- 실적 등록일시
    CONSTRAINT PK_AssemblyResult PRIMARY KEY CLUSTERED (ResultId ASC),
    CONSTRAINT FK_AssemblyResult_WorkOrderMaster FOREIGN KEY (WorkOrderId)
        REFERENCES dbo.WorkOrderMaster (WorkOrderId),
    CONSTRAINT FK_AssemblyResult_ProcessMaster FOREIGN KEY (ProcessId)
        REFERENCES dbo.ProcessMaster (ProcessId),
    CONSTRAINT FK_AssemblyResult_EquipmentMaster FOREIGN KEY (EquipmentId)
        REFERENCES dbo.EquipmentMaster (EquipmentId),
    CONSTRAINT FK_AssemblyResult_LotMaster FOREIGN KEY (LotId)
        REFERENCES dbo.LotMaster (LotId),
    CONSTRAINT FK_AssemblyResult_DefectTypeMaster FOREIGN KEY (DefectTypeId)
        REFERENCES dbo.DefectTypeMaster (DefectTypeId),
    CONSTRAINT CK_AssemblyResult_InputQty CHECK (InputQty > 0),
    CONSTRAINT CK_AssemblyResult_InspectQty CHECK (InspectQty >= 0 AND InspectQty <= InputQty),
    CONSTRAINT CK_AssemblyResult_GoodQty CHECK (GoodQty >= 0),
    CONSTRAINT CK_AssemblyResult_DefectQty CHECK (DefectQty >= 0),
    CONSTRAINT CK_AssemblyResult_QtyBalance CHECK (GoodQty + DefectQty <= InspectQty)
);
GO