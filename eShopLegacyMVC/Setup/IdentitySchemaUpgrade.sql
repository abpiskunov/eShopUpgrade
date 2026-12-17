/*
  IdentitySchemaUpgrade.sql

  MUST be run BEFORE this version of eShopLegacyMVC is deployed against an existing
  ASP.NET Identity 2 database. ASP.NET Core Identity reads columns and tables that the
  Identity 2 schema lacks, so the app fails to sign in or register until this has run.

  - Additive only: nothing is dropped, renamed or retyped, and no rows are deleted.
    The Identity 2 column AspNetUsers.LockoutEndDateUtc is kept and is mapped by the app
    to the ASP.NET Core LockoutEnd property.
  - Idempotent: every step is guarded, so the script can be run more than once.
  - Run it against the Identity database (default: Microsoft.eShopOnContainers.Services.IdentityDb), e.g.
      sqlcmd -S "(LocalDb)\MSSQLLocalDB" -d Microsoft.eShopOnContainers.Services.IdentityDb -i IdentitySchemaUpgrade.sql
*/

SET NOCOUNT ON;
SET QUOTED_IDENTIFIER ON; -- required for the filtered indexes below
GO

-- AspNetUsers
IF COL_LENGTH('dbo.AspNetUsers', 'NormalizedUserName') IS NULL
    ALTER TABLE dbo.AspNetUsers ADD NormalizedUserName nvarchar(256) NULL;
GO
IF COL_LENGTH('dbo.AspNetUsers', 'NormalizedEmail') IS NULL
    ALTER TABLE dbo.AspNetUsers ADD NormalizedEmail nvarchar(256) NULL;
GO
IF COL_LENGTH('dbo.AspNetUsers', 'ConcurrencyStamp') IS NULL
    ALTER TABLE dbo.AspNetUsers ADD ConcurrencyStamp nvarchar(max) NULL;
GO

-- AspNetRoles
IF COL_LENGTH('dbo.AspNetRoles', 'NormalizedName') IS NULL
    ALTER TABLE dbo.AspNetRoles ADD NormalizedName nvarchar(256) NULL;
GO
IF COL_LENGTH('dbo.AspNetRoles', 'ConcurrencyStamp') IS NULL
    ALTER TABLE dbo.AspNetRoles ADD ConcurrencyStamp nvarchar(max) NULL;
GO

-- AspNetUserLogins
IF COL_LENGTH('dbo.AspNetUserLogins', 'ProviderDisplayName') IS NULL
    ALTER TABLE dbo.AspNetUserLogins ADD ProviderDisplayName nvarchar(max) NULL;
GO

-- AspNetRoleClaims
IF OBJECT_ID('dbo.AspNetRoleClaims', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.AspNetRoleClaims (
        Id int IDENTITY(1,1) NOT NULL,
        RoleId nvarchar(128) NOT NULL,
        ClaimType nvarchar(max) NULL,
        ClaimValue nvarchar(max) NULL,
        CONSTRAINT PK_AspNetRoleClaims PRIMARY KEY CLUSTERED (Id),
        CONSTRAINT FK_AspNetRoleClaims_AspNetRoles_RoleId FOREIGN KEY (RoleId)
            REFERENCES dbo.AspNetRoles (Id) ON DELETE CASCADE
    );
    CREATE INDEX IX_AspNetRoleClaims_RoleId ON dbo.AspNetRoleClaims (RoleId);
END
GO

-- AspNetUserTokens
IF OBJECT_ID('dbo.AspNetUserTokens', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.AspNetUserTokens (
        UserId nvarchar(128) NOT NULL,
        LoginProvider nvarchar(128) NOT NULL,
        Name nvarchar(128) NOT NULL,
        Value nvarchar(max) NULL,
        CONSTRAINT PK_AspNetUserTokens PRIMARY KEY CLUSTERED (UserId, LoginProvider, Name),
        CONSTRAINT FK_AspNetUserTokens_AspNetUsers_UserId FOREIGN KEY (UserId)
            REFERENCES dbo.AspNetUsers (Id) ON DELETE CASCADE
    );
END
GO

-- Backfill (only rows where the value is missing)
EXEC('UPDATE dbo.AspNetUsers SET NormalizedUserName = UPPER(UserName) WHERE NormalizedUserName IS NULL AND UserName IS NOT NULL;');
GO
EXEC('UPDATE dbo.AspNetUsers SET NormalizedEmail = UPPER(Email) WHERE NormalizedEmail IS NULL AND Email IS NOT NULL;');
GO
EXEC('UPDATE dbo.AspNetUsers SET ConcurrencyStamp = CONVERT(nvarchar(36), NEWID()) WHERE ConcurrencyStamp IS NULL;');
GO
EXEC('UPDATE dbo.AspNetRoles SET NormalizedName = UPPER(Name) WHERE NormalizedName IS NULL AND Name IS NOT NULL;');
GO
EXEC('UPDATE dbo.AspNetRoles SET ConcurrencyStamp = CONVERT(nvarchar(36), NEWID()) WHERE ConcurrencyStamp IS NULL;');
GO

-- Indexes, guarded by definition (is a column already indexed?) rather than by name.
-- Identity 2 already owns UserNameIndex (on UserName) and RoleNameIndex (on Name); those are
-- left alone. The normalized indexes take the conventional name when it is free, else a Normalized* name.
IF NOT EXISTS (SELECT 1 FROM sys.index_columns ic JOIN sys.indexes i ON i.object_id = ic.object_id AND i.index_id = ic.index_id
               WHERE ic.object_id = OBJECT_ID('dbo.AspNetUsers') AND ic.key_ordinal = 1 AND ic.column_id = COLUMNPROPERTY(ic.object_id, 'NormalizedUserName', 'ColumnId'))
BEGIN
    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UserNameIndex' AND object_id = OBJECT_ID('dbo.AspNetUsers'))
        EXEC('CREATE UNIQUE INDEX UserNameIndex ON dbo.AspNetUsers (NormalizedUserName) WHERE NormalizedUserName IS NOT NULL;');
    ELSE
        EXEC('CREATE UNIQUE INDEX NormalizedUserNameIndex ON dbo.AspNetUsers (NormalizedUserName) WHERE NormalizedUserName IS NOT NULL;');
END
GO
IF NOT EXISTS (SELECT 1 FROM sys.index_columns ic
               WHERE ic.object_id = OBJECT_ID('dbo.AspNetUsers') AND ic.key_ordinal = 1 AND ic.column_id = COLUMNPROPERTY(ic.object_id, 'NormalizedEmail', 'ColumnId'))
    EXEC('CREATE INDEX EmailIndex ON dbo.AspNetUsers (NormalizedEmail);');
GO
IF NOT EXISTS (SELECT 1 FROM sys.index_columns ic
               WHERE ic.object_id = OBJECT_ID('dbo.AspNetRoles') AND ic.key_ordinal = 1 AND ic.column_id = COLUMNPROPERTY(ic.object_id, 'NormalizedName', 'ColumnId'))
BEGIN
    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'RoleNameIndex' AND object_id = OBJECT_ID('dbo.AspNetRoles'))
        EXEC('CREATE UNIQUE INDEX RoleNameIndex ON dbo.AspNetRoles (NormalizedName) WHERE NormalizedName IS NOT NULL;');
    ELSE
        EXEC('CREATE UNIQUE INDEX NormalizedRoleNameIndex ON dbo.AspNetRoles (NormalizedName) WHERE NormalizedName IS NOT NULL;');
END
GO