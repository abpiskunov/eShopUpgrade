-- Brings an ASP.NET Identity 2 database (Microsoft.eShopOnContainers.Services.IdentityDb) up to the shape ASP.NET Core Identity expects.
-- Idempotent and additive: existing accounts, password hashes and tables are kept.
-- Run it once per database (for example with sqlcmd -S "(localdb)\MSSQLLocalDB" -i IdentityCoreSchema.sql).
-- The application never applies it at startup.

IF DB_ID(N'Microsoft.eShopOnContainers.Services.IdentityDb') IS NULL
    CREATE DATABASE [Microsoft.eShopOnContainers.Services.IdentityDb];
GO

USE [Microsoft.eShopOnContainers.Services.IdentityDb];
GO

-- Identity 2 tables, created only on a brand new database.
IF OBJECT_ID(N'dbo.AspNetUsers') IS NULL
    CREATE TABLE dbo.AspNetUsers (
        Id                   nvarchar(128) NOT NULL PRIMARY KEY,
        Email                nvarchar(256) NULL,
        EmailConfirmed       bit           NOT NULL,
        PasswordHash         nvarchar(max) NULL,
        SecurityStamp        nvarchar(max) NULL,
        PhoneNumber          nvarchar(max) NULL,
        PhoneNumberConfirmed bit           NOT NULL,
        TwoFactorEnabled     bit           NOT NULL,
        LockoutEndDateUtc    datetime      NULL,
        LockoutEnabled       bit           NOT NULL,
        AccessFailedCount    int           NOT NULL,
        UserName             nvarchar(256) NOT NULL
    );
IF OBJECT_ID(N'dbo.AspNetRoles') IS NULL
    CREATE TABLE dbo.AspNetRoles (
        Id   nvarchar(128) NOT NULL PRIMARY KEY,
        Name nvarchar(256) NOT NULL
    );
IF OBJECT_ID(N'dbo.AspNetUserRoles') IS NULL
    CREATE TABLE dbo.AspNetUserRoles (
        UserId nvarchar(128) NOT NULL,
        RoleId nvarchar(128) NOT NULL,
        PRIMARY KEY (UserId, RoleId),
        FOREIGN KEY (UserId) REFERENCES dbo.AspNetUsers (Id) ON DELETE CASCADE,
        FOREIGN KEY (RoleId) REFERENCES dbo.AspNetRoles (Id) ON DELETE CASCADE
    );
IF OBJECT_ID(N'dbo.AspNetUserClaims') IS NULL
    CREATE TABLE dbo.AspNetUserClaims (
        Id         int IDENTITY(1,1) NOT NULL PRIMARY KEY,
        UserId     nvarchar(128) NOT NULL,
        ClaimType  nvarchar(max) NULL,
        ClaimValue nvarchar(max) NULL,
        FOREIGN KEY (UserId) REFERENCES dbo.AspNetUsers (Id) ON DELETE CASCADE
    );
IF OBJECT_ID(N'dbo.AspNetUserLogins') IS NULL
    CREATE TABLE dbo.AspNetUserLogins (
        LoginProvider nvarchar(128) NOT NULL,
        ProviderKey   nvarchar(128) NOT NULL,
        UserId        nvarchar(128) NOT NULL,
        PRIMARY KEY (LoginProvider, ProviderKey, UserId),
        FOREIGN KEY (UserId) REFERENCES dbo.AspNetUsers (Id) ON DELETE CASCADE
    );
GO

-- Columns added by Core Identity.
IF COL_LENGTH(N'dbo.AspNetUsers', N'NormalizedUserName') IS NULL ALTER TABLE dbo.AspNetUsers ADD NormalizedUserName nvarchar(256) NULL;
IF COL_LENGTH(N'dbo.AspNetUsers', N'NormalizedEmail')    IS NULL ALTER TABLE dbo.AspNetUsers ADD NormalizedEmail nvarchar(256) NULL;
IF COL_LENGTH(N'dbo.AspNetUsers', N'ConcurrencyStamp')   IS NULL ALTER TABLE dbo.AspNetUsers ADD ConcurrencyStamp nvarchar(max) NULL;
IF COL_LENGTH(N'dbo.AspNetRoles', N'NormalizedName')     IS NULL ALTER TABLE dbo.AspNetRoles ADD NormalizedName nvarchar(256) NULL;
IF COL_LENGTH(N'dbo.AspNetRoles', N'ConcurrencyStamp')   IS NULL ALTER TABLE dbo.AspNetRoles ADD ConcurrencyStamp nvarchar(max) NULL;
IF COL_LENGTH(N'dbo.AspNetUserLogins', N'ProviderDisplayName') IS NULL ALTER TABLE dbo.AspNetUserLogins ADD ProviderDisplayName nvarchar(max) NULL;
GO

-- Core Identity looks users and roles up by their normalized (upper-case) names.
UPDATE dbo.AspNetUsers SET NormalizedUserName = UPPER(UserName) WHERE NormalizedUserName IS NULL;
UPDATE dbo.AspNetUsers SET NormalizedEmail = UPPER(Email) WHERE NormalizedEmail IS NULL AND Email IS NOT NULL;
UPDATE dbo.AspNetUsers SET ConcurrencyStamp = CONVERT(nvarchar(36), NEWID()) WHERE ConcurrencyStamp IS NULL;
UPDATE dbo.AspNetRoles SET NormalizedName = UPPER(Name) WHERE NormalizedName IS NULL;
UPDATE dbo.AspNetRoles SET ConcurrencyStamp = CONVERT(nvarchar(36), NEWID()) WHERE ConcurrencyStamp IS NULL;
GO

IF OBJECT_ID(N'dbo.AspNetRoleClaims') IS NULL
    CREATE TABLE dbo.AspNetRoleClaims (
        Id         int IDENTITY(1,1) NOT NULL PRIMARY KEY,
        RoleId     nvarchar(128) NOT NULL,
        ClaimType  nvarchar(max) NULL,
        ClaimValue nvarchar(max) NULL,
        FOREIGN KEY (RoleId) REFERENCES dbo.AspNetRoles (Id) ON DELETE CASCADE
    );
IF OBJECT_ID(N'dbo.AspNetUserTokens') IS NULL
    CREATE TABLE dbo.AspNetUserTokens (
        UserId        nvarchar(128) NOT NULL,
        LoginProvider nvarchar(128) NOT NULL,
        Name          nvarchar(128) NOT NULL,
        Value         nvarchar(max) NULL,
        PRIMARY KEY (UserId, LoginProvider, Name),
        FOREIGN KEY (UserId) REFERENCES dbo.AspNetUsers (Id) ON DELETE CASCADE
    );
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UserNameIndex' AND object_id = OBJECT_ID(N'dbo.AspNetUsers'))
    CREATE UNIQUE INDEX UserNameIndex ON dbo.AspNetUsers (UserName);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'RoleNameIndex' AND object_id = OBJECT_ID(N'dbo.AspNetRoles'))
    CREATE UNIQUE INDEX RoleNameIndex ON dbo.AspNetRoles (Name);
GO
