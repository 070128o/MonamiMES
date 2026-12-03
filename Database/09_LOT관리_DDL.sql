-- LOT유형/LOT등록유형 마스터 테이블 (LotTypeMaster, LotRegTypeMaster)
--    LOT 구분 및 LOT 등록 방식 관리
USE MonamiMesDb;
GO

IF OBJECT_ID('dbo.LotRegTypeMaster', 'U') IS NOT NULL
    DROP TABLE dbo.LotRegTypeMaster;
GO

IF OBJECT_ID('dbo.LotTypeMaster', 'U') IS NOT NULL
    DROP TABLE dbo.LotTypeMaster;
GO

-- LOT 유형 마스터
CREATE TABLE dbo.LotTypeMaster
(
    LotTypeId       INT IDENTITY(1,1)       NOT NULL,   -- LOT 유형 고유 ID (PK)
    LotTypeCode     NVARCHAR(30)            NOT NULL,   -- LOT 유형 코드
    LotTypeName     NVARCHAR(100)           NOT NULL,   -- LOT 유형명
    UseYn           CHAR(1)                 NOT NULL DEFAULT('Y'), -- 사용 여부
    CreatedDate     DATETIME                NOT NULL DEFAULT(GETDATE()), -- 등록일시
    CONSTRAINT PK_LotTypeMaster PRIMARY KEY CLUSTERED (LotTypeId ASC),
    CONSTRAINT UQ_LotTypeMaster_LotTypeCode UNIQUE (LotTypeCode)
);
GO

-- LOT 등록 유형 마스터
CREATE TABLE dbo.LotRegTypeMaster
(
    LotRegTypeId    INT IDENTITY(1,1)       NOT NULL,   -- LOT 등록 유형 고유 ID (PK)
    LotRegTypeCode  NVARCHAR(30)            NOT NULL,   -- LOT 등록 유형 코드
    LotRegTypeName  NVARCHAR(100)           NOT NULL,   -- LOT 등록 유형명
    UseYn           CHAR(1)                 NOT NULL DEFAULT('Y'), -- 사용 여부
    CreatedDate     DATETIME                NOT NULL DEFAULT(GETDATE()), -- 등록일시
    CONSTRAINT PK_LotRegTypeMaster PRIMARY KEY CLUSTERED (LotRegTypeId ASC),
    CONSTRAINT UQ_LotRegTypeMaster_LotRegTypeCode UNIQUE (LotRegTypeCode)
);
GO