-- BOM 테이블 (ItemBOM)
--    완제품(부모품목)을 구성하는 반제품/원자재(자식품목)와 소요량을 관리
USE MonamiMesDb;
GO

IF OBJECT_ID('dbo.ItemBOM', 'U') IS NOT NULL
    DROP TABLE dbo.ItemBOM;
GO

CREATE TABLE dbo.ItemBOM
(
    BomId           INT IDENTITY(1,1)      NOT NULL,   -- BOM 고유 ID (PK)
    ParentItemId    INT                     NOT NULL,   -- 상위 품목 (완제품/반제품, FK -> ItemMaster)
    ChildItemId     INT                     NOT NULL,   -- 구성 품목 (반제품/원자재, FK -> ItemMaster)
    RequiredQty     DECIMAL(10,2)           NOT NULL,   -- 소요량 (상위품목 1개 생산 시 필요한 하위품목 수량)
    UseYn           CHAR(1)                 NOT NULL DEFAULT('Y'), -- 사용 여부
    CreatedDate     DATETIME                NOT NULL DEFAULT(GETDATE()), -- 등록일시
    CONSTRAINT PK_ItemBOM PRIMARY KEY CLUSTERED (BomId ASC),
    CONSTRAINT FK_ItemBOM_ParentItem FOREIGN KEY (ParentItemId)
        REFERENCES dbo.ItemMaster (ItemId),
    CONSTRAINT FK_ItemBOM_ChildItem FOREIGN KEY (ChildItemId)
        REFERENCES dbo.ItemMaster (ItemId),
    CONSTRAINT UQ_ItemBOM_Parent_Child UNIQUE (ParentItemId, ChildItemId),
    CONSTRAINT CK_ItemBOM_RequiredQty CHECK (RequiredQty > 0),
    CONSTRAINT CK_ItemBOM_NoSelfReference CHECK (ParentItemId <> ChildItemId)
);
GO