-- 작업지시 테이블 (WorkOrderMaster)
--    생산할 품목/수량/지시일자를 관리. 상태 변경(대기→진행→완료)의 대상이 됨
USE MonamiMesDb;
GO

IF OBJECT_ID('dbo.WorkOrderMaster', 'U') IS NOT NULL
    DROP TABLE dbo.WorkOrderMaster;
GO

CREATE TABLE dbo.WorkOrderMaster
(
    WorkOrderId     INT IDENTITY(1,1)      NOT NULL,   -- 작업지시 고유 ID (PK)
    WorkOrderNo     NVARCHAR(30)            NOT NULL,   -- 작업지시번호 ex) 'WO-20260915-001'
    ItemId          INT                     NOT NULL,   -- 생산 대상 품목 (FK -> ItemMaster)
    OrderQty        INT                     NOT NULL,   -- 지시수량 (EA)
    OrderStatus     NVARCHAR(20)            NOT NULL DEFAULT('WAIT'), -- 작지상태: WAIT(대기)/PROGRESS(진행)/DONE(완료)/CANCEL(취소)
    DueDate         DATE                    NOT NULL,   -- 납기일자
    CreatedDate     DATETIME                NOT NULL DEFAULT(GETDATE()), -- 등록일시
    CONSTRAINT PK_WorkOrderMaster PRIMARY KEY CLUSTERED (WorkOrderId ASC),
    CONSTRAINT UQ_WorkOrderMaster_WorkOrderNo UNIQUE (WorkOrderNo),
    CONSTRAINT FK_WorkOrderMaster_ItemMaster FOREIGN KEY (ItemId)
        REFERENCES dbo.ItemMaster (ItemId),
    CONSTRAINT CK_WorkOrderMaster_OrderQty CHECK (OrderQty > 0),
    CONSTRAINT CK_WorkOrderMaster_OrderStatus CHECK (OrderStatus IN ('WAIT', 'PROGRESS', 'DONE', 'CANCEL'))
);
GO