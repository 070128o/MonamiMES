-- 사용자마스터 테이블 (UserMaster)
--    시스템 로그인 및 사용자 관리
USE MonamiMesDb;
GO

IF OBJECT_ID('dbo.UserMaster', 'U') IS NOT NULL
    DROP TABLE dbo.UserMaster;
GO

CREATE TABLE dbo.UserMaster
(
    UserId          INT IDENTITY(1,1)      NOT NULL,   -- 사용자 고유 ID (PK)
    LoginId         NVARCHAR(30)            NOT NULL,   -- 로그인 아이디 ex) 'kim01'
    UserName        NVARCHAR(50)            NOT NULL,   -- 사용자명 ex) '김철수'
    Password        NVARCHAR(200)           NOT NULL,   -- 비밀번호 (해시 처리하여 저장)
    Department      NVARCHAR(50)            NULL,       -- 소속 부서 ex) '생산1팀'
    UseYn           CHAR(1)                 NOT NULL DEFAULT('Y'), -- 사용 여부
    CreatedDate     DATETIME                NOT NULL DEFAULT(GETDATE()), -- 등록일시
    CONSTRAINT PK_UserMaster PRIMARY KEY CLUSTERED (UserId ASC),
    CONSTRAINT UQ_UserMaster_LoginId UNIQUE (LoginId)
);
GO