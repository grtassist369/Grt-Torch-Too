-- Script: 006_business_accounts.sql
-- Purpose: Create business account management tables
-- Version: 1.0.0
-- Date: April 4, 2026

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Table for Business Accounts
CREATE TABLE [dbo].[BusinessAccounts] (
    [Id] NVARCHAR(50) PRIMARY KEY,
    [OwnerId] NVARCHAR(50) NOT NULL,
    [BusinessName] NVARCHAR(255) NOT NULL,
    [BusinessRegistrationNumber] NVARCHAR(100),
    [TaxIdentificationNumber] NVARCHAR(100),
    [LogoUrl] NVARCHAR(500),
    [Website] NVARCHAR(500),
    [PhoneNumber] NVARCHAR(20),
    [Email] NVARCHAR(255),
    [Industry] NVARCHAR(100),
    [BusinessType] NVARCHAR(50),
    [EmployeeCount] INT,
    [AnnualRevenue] DECIMAL(18,2),
    [RegistrationCountry] NVARCHAR(100),
    [RegistrationState] NVARCHAR(100),
    [RegistrationCity] NVARCHAR(100),
    [IsVerified] BIT DEFAULT 0,
    [VerificationStatus] NVARCHAR(50) DEFAULT 'Pending',
    [VerificationDate] DATETIME,
    [VerifiedBy] NVARCHAR(50),
    [ReputationScore] FLOAT DEFAULT 0.0,
    [TotalTransactions] INT DEFAULT 0,
    [TotalVolume] DECIMAL(18,2) DEFAULT 0.00,
    [IsPremium] BIT DEFAULT 0,
    [PremiumExpiryDate] DATETIME,
    [IsActive] BIT DEFAULT 1,
    [CreatedDate] DATETIME DEFAULT GETUTCDATE(),
    [UpdatedDate] DATETIME,
    FOREIGN KEY ([OwnerId]) REFERENCES [dbo].[Users]([Id])
)
GO

-- Index for OwnerId
CREATE INDEX IX_BusinessAccounts_OwnerId ON [dbo].[BusinessAccounts]([OwnerId])
GO

-- Index for Verification Status
CREATE INDEX IX_BusinessAccounts_Status ON [dbo].[BusinessAccounts]([VerificationStatus])
GO

-- Table for Business Transactions
CREATE TABLE [dbo].[BusinessTransactions] (
    [Id] NVARCHAR(50) PRIMARY KEY,
    [BusinessId] NVARCHAR(50) NOT NULL,
    [Amount] DECIMAL(18,2),
    [TransactionType] NVARCHAR(50),
    [TransactionDate] DATETIME DEFAULT GETUTCDATE(),
    [Description] NVARCHAR(500),
    [ReferenceId] NVARCHAR(100),
    FOREIGN KEY ([BusinessId]) REFERENCES [dbo].[BusinessAccounts]([Id])
)
GO

-- Index for BusinessId and Date
CREATE INDEX IX_BusinessTransactions_BusinessId_Date ON [dbo].[BusinessTransactions]([BusinessId], [TransactionDate])
GO

PRINT 'Business account tables creation completed successfully.'
GO
