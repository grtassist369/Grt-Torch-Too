-- Script: 003_identity.sql
-- Purpose: Create identity verification / KYC tables
-- Version: 1.0.0
-- Date: April 4, 2026

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Table for Identity Verification
CREATE TABLE [dbo].[IdentityVerifications] (
    [Id] NVARCHAR(50) PRIMARY KEY,
    [UserId] NVARCHAR(50) NOT NULL,
    [IdentificationType] NVARCHAR(50),
    [IdentificationNumber] NVARCHAR(255) NOT NULL,
    [IssuingCountry] NVARCHAR(100),
    [IssueDate] DATE,
    [ExpirationDate] DATE,
    [DocumentFrontUrl] NVARCHAR(500),
    [DocumentBackUrl] NVARCHAR(500),
    [VerificationStatus] NVARCHAR(50) DEFAULT 'Pending',
    [VerificationMethod] NVARCHAR(50) DEFAULT 'Manual',
    [RejectionReason] NVARCHAR(500),
    [ConfidenceScore] FLOAT DEFAULT 0.0,
    [VerifiedBy] NVARCHAR(50),
    [VerificationDate] DATETIME,
    [CreatedDate] DATETIME DEFAULT GETUTCDATE(),
    [UpdatedDate] DATETIME,
    [AttemptsCount] INT DEFAULT 0,
    [LastAttemptDate] DATETIME,
    FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users]([Id])
)
GO

-- Index for UserId
CREATE INDEX IX_IdentityVerifications_UserId ON [dbo].[IdentityVerifications]([UserId])
GO

-- Index for Status
CREATE INDEX IX_IdentityVerifications_Status ON [dbo].[IdentityVerifications]([VerificationStatus])
GO

-- Table for KYC Verification (compatibility with existing schema)
CREATE TABLE [dbo].[KycVerifications] (
    [Id] NVARCHAR(50) PRIMARY KEY,
    [UserId] NVARCHAR(50) NOT NULL,
    [DocumentType] NVARCHAR(50),
    [DocumentUrl] NVARCHAR(500),
    [VerificationStatus] NVARCHAR(50) DEFAULT 'Pending',
    [CreatedDate] DATETIME DEFAULT GETUTCDATE(),
    [VerifiedDate] DATETIME,
    FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users]([Id])
)
GO

PRINT 'Identity verification tables creation completed successfully.'
GO
