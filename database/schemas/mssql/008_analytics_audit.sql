-- Script: 008_analytics_audit.sql
-- Purpose: Create analytics and audit logging tables
-- Version: 1.0.0
-- Date: April 4, 2026

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Table for Audit Logs
CREATE TABLE [dbo].[AuditLogs] (
    [Id] NVARCHAR(50) PRIMARY KEY,
    [UserId] NVARCHAR(50),
    [EventType] NVARCHAR(100) NOT NULL,
    [EntityType] NVARCHAR(100),
    [EntityId] NVARCHAR(50),
    [Action] NVARCHAR(100),
    [OldValue] NVARCHAR(MAX),
    [NewValue] NVARCHAR(MAX),
    [IpAddress] NVARCHAR(45),
    [UserAgent] NVARCHAR(MAX),
    [Endpoint] NVARCHAR(500),
    [HttpMethod] NVARCHAR(10),
    [HttpStatusCode] INT,
    [Severity] NVARCHAR(50) DEFAULT 'Info',
    [Description] NVARCHAR(MAX),
    [AdditionalData] NVARCHAR(MAX),
    [CreatedDate] DATETIME DEFAULT GETUTCDATE(),
    [IsArchived] BIT DEFAULT 0
)
GO

-- Index for UserId and CreatedDate
CREATE INDEX IX_AuditLogs_UserId_Date ON [dbo].[AuditLogs]([UserId], [CreatedDate])
GO

-- Index for EventType
CREATE INDEX IX_AuditLogs_EventType ON [dbo].[AuditLogs]([EventType])
GO

-- Table for User Journey Tracking
CREATE TABLE [dbo].[UserJourneyLogs] (
    [Id] NVARCHAR(50) PRIMARY KEY,
    [UserId] NVARCHAR(50) NOT NULL,
    [CurrentStage] NVARCHAR(100),
    [PreviousStage] NVARCHAR(100),
    [Milestone] NVARCHAR(100),
    [ProgressPercentage] INT,
    [MilestoneCompletedDate] DATETIME,
    [CreatedDate] DATETIME DEFAULT GETUTCDATE(),
    FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users]([Id])
)
GO

-- Index for UserId
CREATE INDEX IX_UserJourneyLogs_UserId ON [dbo].[UserJourneyLogs]([UserId])
GO

-- Table for Trust Score History
CREATE TABLE [dbo].[TrustScoreHistory] (
    [Id] NVARCHAR(50) PRIMARY KEY,
    [UserId] NVARCHAR(50) NOT NULL,
    [Score] INT,
    [Badge] NVARCHAR(100),
    [Percentile] INT,
    [ChangeReason] NVARCHAR(255),
    [FactorDetails] NVARCHAR(MAX),
    [RecordDate] DATETIME DEFAULT GETUTCDATE(),
    FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users]([Id])
)
GO

-- Index for UserId
CREATE INDEX IX_TrustScoreHistory_UserId ON [dbo].[TrustScoreHistory]([UserId])
GO

-- Table for Complaints
CREATE TABLE [dbo].[Complaints] (
    [Id] NVARCHAR(50) PRIMARY KEY,
    [UserId] NVARCHAR(50) NOT NULL,
    [Title] NVARCHAR(255),
    [Description] NVARCHAR(MAX),
    [Status] NVARCHAR(50) DEFAULT 'Open',
    [Resolution] NVARCHAR(MAX),
    [AssignedTo] NVARCHAR(50),
    [CreatedDate] DATETIME DEFAULT GETUTCDATE(),
    [ResolvedDate] DATETIME,
    FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users]([Id])
)
GO

-- Index for UserId and Status
CREATE INDEX IX_Complaints_UserId_Status ON [dbo].[Complaints]([UserId], [Status])
GO

PRINT 'Analytics and audit tables creation completed successfully.'
GO
