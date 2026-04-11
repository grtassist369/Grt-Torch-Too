-- Script: 005_market_activation.sql
-- Purpose: Create market activation and listing tables
-- Version: 1.0.0
-- Date: April 4, 2026

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Table for Market Activations
CREATE TABLE [dbo].[MarketActivations] (
    [Id] NVARCHAR(50) PRIMARY KEY,
    [UserId] NVARCHAR(50) NOT NULL,
    [FeatureName] NVARCHAR(100) NOT NULL,
    [IsActive] BIT DEFAULT 1,
    [ActivationDate] DATETIME DEFAULT GETUTCDATE(),
    [DeactivationDate] DATETIME,
    [ViewCount] INT DEFAULT 0,
    [ClickCount] INT DEFAULT 0,
    [ConversionCount] INT DEFAULT 0,
    [TotalRevenue] DECIMAL(18,2) DEFAULT 0.00,
    [ActiveListings] INT DEFAULT 0,
    [TotalListings] INT DEFAULT 0,
    [Status] NVARCHAR(50) DEFAULT 'Active',
    [FeatureSettings] NVARCHAR(MAX),
    [CreatedDate] DATETIME DEFAULT GETUTCDATE(),
    [UpdatedDate] DATETIME,
    FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users]([Id])
)
GO

-- Index for UserId
CREATE INDEX IX_MarketActivations_UserId ON [dbo].[MarketActivations]([UserId])
GO

-- Table for Market Listings
CREATE TABLE [dbo].[MarketListings] (
    [Id] NVARCHAR(50) PRIMARY KEY,
    [UserId] NVARCHAR(50) NOT NULL,
    [MarketActivationId] NVARCHAR(50) NOT NULL,
    [Title] NVARCHAR(255) NOT NULL,
    [Description] NVARCHAR(MAX),
    [Category] NVARCHAR(100),
    [SubCategory] NVARCHAR(100),
    [Price] DECIMAL(18,2),
    [Currency] NVARCHAR(10) DEFAULT 'USD',
    [IsNegotiable] BIT DEFAULT 0,
    [ListingType] NVARCHAR(50),
    [Duration] INT,
    [IsActive] BIT DEFAULT 1,
    [ViewCount] INT DEFAULT 0,
    [SaveCount] INT DEFAULT 0,
    [InquiryCount] INT DEFAULT 0,
    [ContractCount] INT DEFAULT 0,
    [AverageRating] FLOAT DEFAULT 0.0,
    [Tags] NVARCHAR(MAX),
    [ImageUrls] NVARCHAR(MAX),
    [CreatedDate] DATETIME DEFAULT GETUTCDATE(),
    [UpdatedDate] DATETIME,
    [ExpirationDate] DATETIME,
    FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users]([Id]),
    FOREIGN KEY ([MarketActivationId]) REFERENCES [dbo].[MarketActivations]([Id])
)
GO

-- Index for UserId
CREATE INDEX IX_MarketListings_UserId ON [dbo].[MarketListings]([UserId])
GO

-- Index for Active and Category
CREATE INDEX IX_MarketListings_Active_Category ON [dbo].[MarketListings]([IsActive], [Category])
GO

PRINT 'Market activation tables creation completed successfully.'
GO
