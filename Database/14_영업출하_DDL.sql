-- 영업출하 테이블 (SalesShipping)
--    수주된 완제품의 실제 출하 내역을 기록
USE MonamiMesDb;
GO

IF OBJECT_ID('dbo.SalesShipping', 'U') IS NOT NULL
    DROP TABLE dbo.SalesShipping;
GO

CREATE TABLE dbo.SalesShipping
(
    ShippingId      INT IDENTITY(1,1)      NOT NULL,   -- 출하 고유 ID (PK)
    SoId            INT                     NOT NULL,   -- 대상 수주 (FK -> SalesOrderMaster)
    ShippedQty      INT                     NOT NULL,   -- 출하수량 (EA)
    ShippedDate     DATETIME                NOT NULL DEFAULT(GETDATE()), -- 출하일시
    CONSTRAINT PK_SalesShipping PRIMARY KEY CLUSTERED (ShippingId ASC),
    CONSTRAINT FK_SalesShipping_SalesOrderMaster FOREIGN KEY (SoId)
        REFERENCES dbo.SalesOrderMaster (SoId),
    CONSTRAINT CK_SalesShipping_ShippedQty CHECK (ShippedQty > 0)
);
GO