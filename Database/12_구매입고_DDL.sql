-- 구매입고 테이블 (PurchaseReceiving)
--    발주된 원자재가 실제로 입고된 내역을 기록
USE MonamiMesDb;
GO

IF OBJECT_ID('dbo.PurchaseReceiving', 'U') IS NOT NULL
    DROP TABLE dbo.PurchaseReceiving;
GO

CREATE TABLE dbo.PurchaseReceiving
(
    ReceivingId     INT IDENTITY(1,1)      NOT NULL,   -- 입고 고유 ID (PK)
    PoId            INT                     NOT NULL,   -- 대상 발주 (FK -> PurchaseOrderMaster)
    ReceivedQty     INT                     NOT NULL,   -- 입고수량 (EA)
    ReceivedDate    DATETIME                NOT NULL DEFAULT(GETDATE()), -- 입고일시
    CONSTRAINT PK_PurchaseReceiving PRIMARY KEY CLUSTERED (ReceivingId ASC),
    CONSTRAINT FK_PurchaseReceiving_PurchaseOrderMaster FOREIGN KEY (PoId)
        REFERENCES dbo.PurchaseOrderMaster (PoId),
    CONSTRAINT CK_PurchaseReceiving_ReceivedQty CHECK (ReceivedQty > 0)
);
GO