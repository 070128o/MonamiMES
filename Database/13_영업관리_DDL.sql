-- 영업수주 테이블 (SalesOrderMaster)
--    고객의 완제품 주문 정보를 관리
USE MonamiMesDb;
GO

IF OBJECT_ID('dbo.SalesOrderMaster', 'U') IS NOT NULL
    DROP TABLE dbo.SalesOrderMaster;
GO

CREATE TABLE dbo.SalesOrderMaster
(
    SoId            INT IDENTITY(1,1)      NOT NULL,   -- 수주 고유 ID (PK)
    SoNo            NVARCHAR(30)            NOT NULL,   -- 수주번호 ex) 'SO-20260916-001'
    ItemId          INT                     NOT NULL,   -- 수주 대상 품목 (FK -> ItemMaster)
    OrderQty        INT                     NOT NULL,   -- 수주수량 (EA)
    SoStatus        NVARCHAR(20)            NOT NULL DEFAULT('WAIT'), -- 수주상태: WAIT(대기)/SHIPPED(출하완료)/CANCEL(취소)
    DueDate         DATE                    NOT NULL,   -- 납품예정일
    CreatedDate     DATETIME                NOT NULL DEFAULT(GETDATE()), -- 등록일시
    CONSTRAINT PK_SalesOrderMaster PRIMARY KEY CLUSTERED (SoId ASC),
    CONSTRAINT UQ_SalesOrderMaster_SoNo UNIQUE (SoNo),
    CONSTRAINT FK_SalesOrderMaster_ItemMaster FOREIGN KEY (ItemId)
        REFERENCES dbo.ItemMaster (ItemId),
    CONSTRAINT CK_SalesOrderMaster_OrderQty CHECK (OrderQty > 0),
    CONSTRAINT CK_SalesOrderMaster_SoStatus CHECK (SoStatus IN ('WAIT', 'SHIPPED', 'CANCEL'))
);
GO