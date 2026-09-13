-- 공정마스터 테이블 (ProcessMaster)
--    실제 운영 중인 공정 각각을 관리 ex) 사출1공정, 조립1공정
IF OBJECT_ID('dbo.ProcessMaster', 'U') IS NOT NULL
    DROP TABLE dbo.ProcessMaster;
GO

CREATE TABLE dbo.ProcessMaster
(
    ProcessId       INT IDENTITY(1,1)      NOT NULL,   -- 공정 고유 ID (PK)
    ProcessCode     NVARCHAR(30)            NOT NULL,   -- 공정 코드 ex) 'INJ-01'
    ProcessName     NVARCHAR(100)           NOT NULL,   -- 공정명 ex) '사출1공정'
    ProcessType     NVARCHAR(20)            NOT NULL,   -- 공정구분: 'INJECTION'(사출), 'ASSEMBLY'(조립/검사)
    UseYn           CHAR(1)                 NOT NULL DEFAULT('Y'), -- 사용 여부
    CreatedDate     DATETIME                NOT NULL DEFAULT(GETDATE()), -- 등록일시
    CONSTRAINT PK_ProcessMaster PRIMARY KEY CLUSTERED (ProcessId ASC),
    CONSTRAINT UQ_ProcessMaster_ProcessCode UNIQUE (ProcessCode),
    CONSTRAINT CK_ProcessMaster_ProcessType CHECK (ProcessType IN ('INJECTION', 'ASSEMBLY'))
);
GO