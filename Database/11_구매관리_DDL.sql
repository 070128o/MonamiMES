-- 구매발주 테이블 (PurchaseOrderMaster)
--    원자재/부자재의 구매 발주 정보를 관리
USE MonamiMesDb;
GO

IF OBJECT_ID('dbo.PurchaseOrderMaster', 'U') IS NOT NULL
    DROP TABLE dbo.PurchaseOrderMaster;
GO

CREATE TABLE dbo.PurchaseOrderMaster
(
    PoId            INT IDENTITY(1,1)      NOT NULL,   -- 발주 고유 ID (PK)
    PoNo            NVARCHAR(30)            NOT NULL,   -- 발주번호 ex) 'PO-20260916-001'
    ItemId          INT                     NOT NULL,   -- 발주 대상 품목 (FK -> ItemMaster)
    OrderQty        INT                     NOT NULL,   -- 발주수량 (EA)
    PoStatus        NVARCHAR(20)            NOT NULL DEFAULT('WAIT'), -- 발주상태: WAIT(대기)/RECEIVED(입고완료)/CANCEL(취소)
    ExpectedDate    DATE                    NOT NULL,   -- 입고예정일
    CreatedDate     DATETIME                NOT NULL DEFAULT(GETDATE()), -- 등록일시
    CONSTRAINT PK_PurchaseOrderMaster PRIMARY KEY CLUSTERED (PoId ASC),
    CONSTRAINT UQ_PurchaseOrderMaster_PoNo UNIQUE (PoNo),
    CONSTRAINT FK_PurchaseOrderMaster_ItemMaster FOREIGN KEY (ItemId)
        REFERENCES dbo.ItemMaster (ItemId),
    CONSTRAINT CK_PurchaseOrderMaster_OrderQty CHECK (OrderQty > 0),
    CONSTRAINT CK_PurchaseOrderMaster_PoStatus CHECK (PoStatus IN ('WAIT', 'RECEIVED', 'CANCEL'))
);
GO