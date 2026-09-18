-- 원자재투입 테이블 (MaterialInput)
--    작업지시에 원자재/반제품을 투입(소비)한 내역을 기록 (PDA 스캔 등록 대상)
USE MonamiMesDb;
GO

IF OBJECT_ID('dbo.MaterialInput', 'U') IS NOT NULL
    DROP TABLE dbo.MaterialInput;
GO

CREATE TABLE dbo.MaterialInput
(
    InputId         INT IDENTITY(1,1)      NOT NULL,   -- 투입 고유 ID (PK)
    WorkOrderId     INT                     NOT NULL,   -- 대상 작업지시 (FK -> WorkOrderMaster)
    ItemId          INT                     NOT NULL,   -- 투입 자재 (FK -> ItemMaster)
    InputQty        INT                     NOT NULL,   -- 투입수량 (EA)
    InputDate       DATETIME                NOT NULL DEFAULT(GETDATE()), -- 투입일시
    CONSTRAINT PK_MaterialInput PRIMARY KEY CLUSTERED (InputId ASC),
    CONSTRAINT FK_MaterialInput_WorkOrderMaster FOREIGN KEY (WorkOrderId)
        REFERENCES dbo.WorkOrderMaster (WorkOrderId),
    CONSTRAINT FK_MaterialInput_ItemMaster FOREIGN KEY (ItemId)
        REFERENCES dbo.ItemMaster (ItemId),
    CONSTRAINT CK_MaterialInput_InputQty CHECK (InputQty > 0)
);
GO