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

-- Indexes, guarded by definition: an index is skipped only when an enabled single-column index of the
-- required shape (unique and filtered on NOT NULL for the user name and role name) already exists on the
-- normalized column. Identity 2's own indexes (e.g. UserNameIndex on UserName, RoleNameIndex on Name,
-- or any EmailIndex on Email) are left alone; when the conventional name is taken the index gets a
-- collision-safe Normalized* name instead.
DECLARE @name sysname;
IF NOT EXISTS (SELECT 1 FROM sys.indexes i JOIN sys.index_columns ic ON ic.object_id = i.object_id AND ic.index_id = i.index_id
               WHERE i.object_id = OBJECT_ID('dbo.AspNetUsers') AND i.is_disabled = 0 AND i.is_unique = 1 AND i.has_filter = 1 AND REPLACE(REPLACE(REPLACE(REPLACE(i.filter_definition,'[',''),']',''),'(',''),')','') = 'NormalizedUserName IS NOT NULL'
                 AND ic.key_ordinal = 1 AND ic.column_id = COLUMNPROPERTY(i.object_id, 'NormalizedUserName', 'ColumnId')
                 AND NOT EXISTS (SELECT 1 FROM sys.index_columns k WHERE k.object_id = i.object_id AND k.index_id = i.index_id AND k.key_ordinal > 1))
BEGIN
    SET @name = CASE
        WHEN NOT EXISTS (SELECT 1 FROM sys.stats WHERE name = 'UserNameIndex' AND object_id = OBJECT_ID('dbo.AspNetUsers')) THEN 'UserNameIndex'
        WHEN NOT EXISTS (SELECT 1 FROM sys.stats WHERE name = 'NormalizedUserNameIndex' AND object_id = OBJECT_ID('dbo.AspNetUsers')) THEN 'NormalizedUserNameIndex'
        ELSE 'NormalizedUserNameIndex_Core' END;
    EXEC('CREATE UNIQUE INDEX ' + @name + ' ON dbo.AspNetUsers (NormalizedUserName) WHERE NormalizedUserName IS NOT NULL;');
END
GO
DECLARE @name sysname;
IF NOT EXISTS (SELECT 1 FROM sys.indexes i JOIN sys.index_columns ic ON ic.object_id = i.object_id AND ic.index_id = i.index_id
               WHERE i.object_id = OBJECT_ID('dbo.AspNetUsers') AND i.is_disabled = 0 AND i.has_filter = 0
                 AND ic.key_ordinal = 1 AND ic.column_id = COLUMNPROPERTY(i.object_id, 'NormalizedEmail', 'ColumnId')
                 AND NOT EXISTS (SELECT 1 FROM sys.index_columns k WHERE k.object_id = i.object_id AND k.index_id = i.index_id AND k.key_ordinal > 1))
BEGIN
    SET @name = CASE
        WHEN NOT EXISTS (SELECT 1 FROM sys.stats WHERE name = 'EmailIndex' AND object_id = OBJECT_ID('dbo.AspNetUsers')) THEN 'EmailIndex'
        WHEN NOT EXISTS (SELECT 1 FROM sys.stats WHERE name = 'NormalizedEmailIndex' AND object_id = OBJECT_ID('dbo.AspNetUsers')) THEN 'NormalizedEmailIndex'
        ELSE 'NormalizedEmailIndex_Core' END;
    EXEC('CREATE INDEX ' + @name + ' ON dbo.AspNetUsers (NormalizedEmail);');
END
GO
DECLARE @name sysname;
IF NOT EXISTS (SELECT 1 FROM sys.indexes i JOIN sys.index_columns ic ON ic.object_id = i.object_id AND ic.index_id = i.index_id
               WHERE i.object_id = OBJECT_ID('dbo.AspNetRoles') AND i.is_disabled = 0 AND i.is_unique = 1 AND i.has_filter = 1 AND REPLACE(REPLACE(REPLACE(REPLACE(i.filter_definition,'[',''),']',''),'(',''),')','') = 'NormalizedName IS NOT NULL'
                 AND ic.key_ordinal = 1 AND ic.column_id = COLUMNPROPERTY(i.object_id, 'NormalizedName', 'ColumnId')
                 AND NOT EXISTS (SELECT 1 FROM sys.index_columns k WHERE k.object_id = i.object_id AND k.index_id = i.index_id AND k.key_ordinal > 1))
BEGIN
    SET @name = CASE
        WHEN NOT EXISTS (SELECT 1 FROM sys.stats WHERE name = 'RoleNameIndex' AND object_id = OBJECT_ID('dbo.AspNetRoles')) THEN 'RoleNameIndex'
        WHEN NOT EXISTS (SELECT 1 FROM sys.stats WHERE name = 'NormalizedRoleNameIndex' AND object_id = OBJECT_ID('dbo.AspNetRoles')) THEN 'NormalizedRoleNameIndex'
        ELSE 'NormalizedRoleNameIndex_Core' END;
    EXEC('CREATE UNIQUE INDEX ' + @name + ' ON dbo.AspNetRoles (NormalizedName) WHERE NormalizedName IS NOT NULL;');
END
GO
