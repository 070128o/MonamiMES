-- 불량유형마스터 테이블 (DefectTypeMaster)
--    실제 운영 중인 불량유형 각각을 관리 ex) 스크래치, 미성형, 치수불량
USE MonamiMesDb;
GO

IF OBJECT_ID('dbo.DefectTypeMaster', 'U') IS NOT NULL
    DROP TABLE dbo.DefectTypeMaster;
GO

CREATE TABLE dbo.DefectTypeMaster
(
    DefectTypeId    INT IDENTITY(1,1)      NOT NULL,   -- 불량유형 고유 ID (PK)
    DefectCode      NVARCHAR(30)            NOT NULL,   -- 불량유형 코드 ex) 'DEF-SCR'
    DefectName      NVARCHAR(100)           NOT NULL,   -- 불량유형명 ex) '스크래치'
    ProcessType     NVARCHAR(20)            NOT NULL,   -- 발생 공정구분: 'INJECTION'(사출), 'ASSEMBLY'(조립/검사)
    UseYn           CHAR(1)                 NOT NULL DEFAULT('Y'), -- 사용 여부
    CreatedDate     DATETIME                NOT NULL DEFAULT(GETDATE()), -- 등록일시
    CONSTRAINT PK_DefectTypeMaster PRIMARY KEY CLUSTERED (DefectTypeId ASC),
    CONSTRAINT UQ_DefectTypeMaster_DefectCode UNIQUE (DefectCode),
    CONSTRAINT CK_DefectTypeMaster_ProcessType CHECK (ProcessType IN ('INJECTION', 'ASSEMBLY'))
);
GO