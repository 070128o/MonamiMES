--1.DB생성
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'MonamiMesDB')
BEGIN
	CREATE DATABASE MonamiMesDB;
END
GO

USE MonamiMesDB;
GO

--2.공통코드 테이블 ex) 공정구분, 불량유형, LOT유형 등
IF OBJECT_ID('dbo.CommonCode', 'U') IS NOT NULL
	DROP TABLE dbo.CommonCode;
GO

CREATE TABLE dbo.CommonCode
(
	CommonCodeId	INT IDENTITY(1,1)	NOT NULL, --공통코드 고유ID (PK)
	GroupCode	NVARCHAR(20)	NOT NULL, --코드 그룹 ex) PROC_TYPE, DEFECT_TYPE
	DetailCode	NVARCHAR(20)	NOT NULL, --그룹 내 상세 코드 ex) INJECTION, ASSEMBLY
	CodeName	NVARCHAR(100)	NOT NULL, --코드명(화면 표시용) ex) 사출공정
	SortOrder	INT	NOT NULL DEFAULT(0), --정렬 순서
	UseYn	CHAR(1)	NOT NULL DEFAULT('Y'), --사용 여부(Y/N)
	CreatedDate	DATEtiME	NOT NULL DEFAULT(GETDATE()), --등록일시
	CONSTRAINT PK_CommonCode PRIMARY KEY CLUSTERED (CommonCodeId ASC),
	CONSTRAINT UQ_CommonCode_Group_Detail UNIQUE (GroupCode, DetailCode)
);
GO

--3.품목정보 테이블 - 원자재/반제품(사출)/완제품(볼펜) 통합 관리
IF OBJECT_ID('dbo.ItemMaster','U') IS NOT NULL
	DROP TABLE dbo.ItemMaster;
GO

CREATE TABLE dbo.ItemMaster
(
	ItemId	INT IDENTITY(1,1)	NOT NULL, --품목의 고유 ID (PK)
	ItemCode	NVARCHAR(30)	NOT NULL, --품목 코드ex) FG-153-BLK
	ItemName	NVARCHAR(100)	NOT NULL, --품목명 ex) 모나미153 볼펜(흑)
	ItemType	NVARCHAR(20)	NOT NULL, --품목 구분 ex) RAW(원자재), SEMI(번제품)
	Unit	NVARCHAR(10)	NOT NULL DEFAULT('EA'), -- 수량 단위(EA 고정)
	SafetyStock	INT	NOT NULL DEFAULT(0), --안전재고 수량
	UseYn	CHAR(1)	NOT NULL DEFAULT('Y'), --사용 여부
	CreatedDate	DATETIME	NOT NULL DEFAULT(GETDATE()), --등록일시
	CONSTRAINT PK_ItemMaster PRIMARY KEY CLUSTERED (ItemId ASC),
	CONSTRAINT UQ_ItemMaster_ItemCode UNIQUE (ItemCode),
	CONSTRAINT CK_ItemMaster_ItemType CHECK (ItemType IN ('RAW', 'SEMI', 'FINISHED'))
);
GO

--4.초기데이터(공통코드 - 공정구분 예시)
INSERT INTO dbo.CommonCode (GroupCode, DetailCode, CodeName, SortOrder)
VALUES
	('PROC_TYPE', 'INJECTION', N'사출공정', 1),
	('PROC_TYPE', 'ASSEMBLY', N'조립/검사공정', 2);
GO