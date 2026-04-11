-- Script: 001_users.sql
-- Purpose: Create base user management tables
-- Version: 1.0.0
-- Date: April 4, 2026

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Table for Users
CREATE TABLE [dbo].[Users] (
    [Id] NVARCHAR(50) PRIMARY KEY,
    [Email] NVARCHAR(255) NOT NULL UNIQUE,
    [PasswordHash] NVARCHAR(MAX) NOT NULL,
    [FirstName] NVARCHAR(100),
    [LastName] NVARCHAR(100),
    [IsEmailVerified] BIT DEFAULT 0,
    [IsPhoneVerified] BIT DEFAULT 0,
    [PhoneNumber] NVARCHAR(20),
    [ProfileImageUrl] NVARCHAR(500),
    [IsActive] BIT DEFAULT 1,
    [IsDeleted] BIT DEFAULT 0,
    [CreatedDate] DATETIME DEFAULT GETUTCDATE(),
    [UpdatedDate] DATETIME,
    [LastLoginDate] DATETIME
)
GO

-- Index for Email
CREATE INDEX IX_Users_Email ON [dbo].[Users]([Email])
GO

-- Index for IsActive
CREATE INDEX IX_Users_IsActive ON [dbo].[Users]([IsActive])
GO

-- Table for ApiKeys
CREATE TABLE [dbo].[ApiKeys] (
    [Id] NVARCHAR(50) PRIMARY KEY,
    [UserId] NVARCHAR(50) NOT NULL,
    [KeyHash] NVARCHAR(MAX) NOT NULL,
    [Description] NVARCHAR(255),
    [IsActive] BIT DEFAULT 1,
    [LastUsedDate] DATETIME,
    [CreatedDate] DATETIME DEFAULT GETUTCDATE(),
    [ExpiryDate] DATETIME,
    FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users]([Id])
)
GO

-- Index for UserId
CREATE INDEX IX_ApiKeys_UserId ON [dbo].[ApiKeys]([UserId])
GO

-- Table for LoginLogs
CREATE TABLE [dbo].[LoginLogs] (
    [Id] NVARCHAR(50) PRIMARY KEY,
    [UserId] NVARCHAR(50) NOT NULL,
    [IpAddress] NVARCHAR(45),
    [UserAgent] NVARCHAR(MAX),
    [IsSuccessful] BIT,
    [FailureReason] NVARCHAR(255),
    [CreatedDate] DATETIME DEFAULT GETUTCDATE(),
    FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users]([Id])
)
GO

-- Index for UserId and CreatedDate
CREATE INDEX IX_LoginLogs_UserId_Date ON [dbo].[LoginLogs]([UserId], [CreatedDate])
GO

PRINT 'Users table creation completed successfully.'
GO
