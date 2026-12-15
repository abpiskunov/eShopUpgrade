using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Linq;

namespace eShopLegacyMVC.Models.Infrastructure
{
    // Brings an ASP.NET Identity 2 database (v2 schema) up to what ASP.NET Core Identity expects.
    // Every change is additive: no column or table is dropped, renamed or retyped.
    public static class IdentitySchemaUpgrader
    {
        private static readonly object Gate = new object();
        private static bool upgraded;

        public const string UpgradeScript = @"
IF COL_LENGTH('dbo.AspNetUsers', 'NormalizedUserName') IS NULL
BEGIN
    ALTER TABLE [dbo].[AspNetUsers] ADD [NormalizedUserName] nvarchar(256) NULL;
    EXEC('UPDATE [dbo].[AspNetUsers] SET [NormalizedUserName] = UPPER([UserName])');
END
IF COL_LENGTH('dbo.AspNetUsers', 'NormalizedEmail') IS NULL
BEGIN
    ALTER TABLE [dbo].[AspNetUsers] ADD [NormalizedEmail] nvarchar(256) NULL;
    EXEC('UPDATE [dbo].[AspNetUsers] SET [NormalizedEmail] = UPPER([Email])');
END
IF COL_LENGTH('dbo.AspNetUsers', 'ConcurrencyStamp') IS NULL
BEGIN
    ALTER TABLE [dbo].[AspNetUsers] ADD [ConcurrencyStamp] nvarchar(max) NULL;
    EXEC('UPDATE [dbo].[AspNetUsers] SET [ConcurrencyStamp] = CONVERT(nvarchar(36), NEWID())');
END
IF OBJECT_ID('dbo.AspNetRoles', 'U') IS NOT NULL AND COL_LENGTH('dbo.AspNetRoles', 'NormalizedName') IS NULL
BEGIN
    ALTER TABLE [dbo].[AspNetRoles] ADD [NormalizedName] nvarchar(256) NULL;
    EXEC('UPDATE [dbo].[AspNetRoles] SET [NormalizedName] = UPPER([Name])');
END
IF OBJECT_ID('dbo.AspNetRoles', 'U') IS NOT NULL AND COL_LENGTH('dbo.AspNetRoles', 'ConcurrencyStamp') IS NULL
BEGIN
    ALTER TABLE [dbo].[AspNetRoles] ADD [ConcurrencyStamp] nvarchar(max) NULL;
    EXEC('UPDATE [dbo].[AspNetRoles] SET [ConcurrencyStamp] = CONVERT(nvarchar(36), NEWID())');
END
IF OBJECT_ID('dbo.AspNetUserLogins', 'U') IS NOT NULL AND COL_LENGTH('dbo.AspNetUserLogins', 'ProviderDisplayName') IS NULL
BEGIN
    ALTER TABLE [dbo].[AspNetUserLogins] ADD [ProviderDisplayName] nvarchar(max) NULL;
END
IF OBJECT_ID('dbo.AspNetRoleClaims', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[AspNetRoleClaims] (
        [Id] int NOT NULL IDENTITY,
        [RoleId] nvarchar(128) NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [dbo].[AspNetRoles] ([Id]) ON DELETE CASCADE
    );
END
IF OBJECT_ID('dbo.AspNetUserTokens', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[AspNetUserTokens] (
        [UserId] nvarchar(128) NOT NULL,
        [LoginProvider] nvarchar(128) NOT NULL,
        [Name] nvarchar(128) NOT NULL,
        [Value] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
        CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END";

        public static void EnsureUpgraded(DbContext context)
        {
            // In-memory and other providers (and UseMockData runs without a database) are left alone.
            if (upgraded || !context.Database.IsSqlServer())
            {
                return;
            }

            lock (Gate)
            {
                if (upgraded)
                {
                    return;
                }

                Upgrade(context);
                upgraded = true;
            }
        }

        private static void Upgrade(DbContext context)
        {
            var creator = (IRelationalDatabaseCreator)context.GetService<IDatabaseCreator>();
            if (!creator.Exists())
            {
                creator.Create();
            }

            var usersTableExists = context.Database
                .SqlQueryRaw<int>("SELECT CASE WHEN OBJECT_ID('dbo.AspNetUsers', 'U') IS NULL THEN 0 ELSE 1 END AS [Value]")
                .AsEnumerable()
                .First() == 1;

            if (!usersTableExists)
            {
                creator.CreateTables();
                return;
            }

            context.Database.ExecuteSqlRaw(UpgradeScript);
        }
    }
}
