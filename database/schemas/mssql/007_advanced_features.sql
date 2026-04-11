-- Script: 007_advanced_features.sql
-- Purpose: Create advanced features tables
-- Version: 1.0.0
-- Date: April 4, 2026

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Table for Advanced Features
CREATE TABLE [dbo].[AdvancedFeatures] (
    [Id] NVARCHAR(50) PRIMARY KEY,
    [UserId] NVARCHAR(50) NOT NULL,
    [FaceRecognitionEnabled] BIT DEFAULT 0,
    [LocationTrackingEnabled] BIT DEFAULT 0,
    [MultiLanguageSupport] BIT DEFAULT 0,
    [AdvancedAnalytics] BIT DEFAULT 0,
    [ApiIntegration] BIT DEFAULT 0,
    [CustomBranding] BIT DEFAULT 0,
    [PrioritySupport] BIT DEFAULT 0,
    [AdvancedReporting] BIT DEFAULT 0,
    [EnabledLanguages] NVARCHAR(MAX),
    [RegisteredDevices] NVARCHAR(MAX),
    [FeatureSettings] NVARCHAR(MAX),
    [ActivationDate] DATETIME DEFAULT GETUTCDATE(),
    [ExpirationDate] DATETIME,
    [IsActive] BIT DEFAULT 1,
    [CreatedDate] DATETIME DEFAULT GETUTCDATE(),
    [UpdatedDate] DATETIME,
    FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users]([Id])
)
GO

-- Index for UserId
CREATE INDEX IX_AdvancedFeatures_UserId ON [dbo].[AdvancedFeatures]([UserId])
GO

-- Table for Vault Items (for secure storage)
CREATE TABLE [dbo].[VaultItems] (
    [Id] NVARCHAR(50) PRIMARY KEY,
    [UserId] NVARCHAR(50) NOT NULL,
    [ItemType] NVARCHAR(50),
    [EncryptedData] NVARCHAR(MAX),
    [IsActive] BIT DEFAULT 1,
    [CreatedDate] DATETIME DEFAULT GETUTCDATE(),
    FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users]([Id])
)
GO

-- Index for UserId
CREATE INDEX IX_VaultItems_UserId ON [dbo].[VaultItems]([UserId])
GO

PRINT 'Advanced features tables creation completed successfully.'
GO
