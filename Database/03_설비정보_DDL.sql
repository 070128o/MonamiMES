USE MonamiMesDb;
GO

-- 설비마스터 테이블 (EquipmentMaster)
--    각 공정에서 사용하는 실제 설비(사출성형기, 조립라인 등)를 관리
IF OBJECT_ID('dbo.EquipmentMaster', 'U') IS NOT NULL
    DROP TABLE dbo.EquipmentMaster;
GO

CREATE TABLE dbo.EquipmentMaster
(
    EquipmentId     INT IDENTITY(1,1)      NOT NULL,   -- 설비 고유 ID (PK)
    EquipmentCode   NVARCHAR(30)            NOT NULL,   -- 설비 코드 ex) 'INJ-M01'
    EquipmentName   NVARCHAR(100)           NOT NULL,   -- 설비명 ex) '사출성형기 1호기'
    ProcessId       INT                     NOT NULL,   -- 이 설비가 속한 공정 (FK -> ProcessMaster)
    UseYn           CHAR(1)                 NOT NULL DEFAULT('Y'), -- 사용 여부
    CreatedDate     DATETIME                NOT NULL DEFAULT(GETDATE()), -- 등록일시
    CONSTRAINT PK_EquipmentMaster PRIMARY KEY CLUSTERED (EquipmentId ASC),
    CONSTRAINT UQ_EquipmentMaster_EquipmentCode UNIQUE (EquipmentCode),
    CONSTRAINT FK_EquipmentMaster_ProcessMaster FOREIGN KEY (ProcessId)
        REFERENCES dbo.ProcessMaster (ProcessId)
);
GO