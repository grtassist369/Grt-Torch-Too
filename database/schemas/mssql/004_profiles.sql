-- Script: 004_profiles.sql
-- Purpose: Create user profile and portfolio tables
-- Version: 1.0.0
-- Date: April 4, 2026

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Table for User Profiles
CREATE TABLE [dbo].[UserProfiles] (
    [Id] NVARCHAR(50) PRIMARY KEY,
    [UserId] NVARCHAR(50) NOT NULL UNIQUE,
    [Bio] NVARCHAR(MAX),
    [ProfileImageUrl] NVARCHAR(500),
    [CoverImageUrl] NVARCHAR(500),
    [Headline] NVARCHAR(255),
    [Location] NVARCHAR(255),
    [Website] NVARCHAR(500),
    [LinkedInUrl] NVARCHAR(500),
    [TwitterHandle] NVARCHAR(255),
    [GitHubUrl] NVARCHAR(500),
    [PortfolioUrl] NVARCHAR(500),
    [ProfessionalTitle] NVARCHAR(255),
    [Industry] NVARCHAR(100),
    [YearsOfExperience] INT,
    [IsPublic] BIT DEFAULT 1,
    [ProfileCompleteness] INT DEFAULT 0,
    [ViewCount] INT DEFAULT 0,
    [EndorsementCount] INT DEFAULT 0,
    [AverageRating] FLOAT DEFAULT 0.0,
    [CreatedDate] DATETIME DEFAULT GETUTCDATE(),
    [UpdatedDate] DATETIME,
    FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users]([Id])
)
GO

-- Index for UserId
CREATE INDEX IX_UserProfiles_UserId ON [dbo].[UserProfiles]([UserId])
GO

-- Table for Portfolio Items
CREATE TABLE [dbo].[PortfolioItems] (
    [Id] NVARCHAR(50) PRIMARY KEY,
    [ProfileId] NVARCHAR(50) NOT NULL,
    [Title] NVARCHAR(255) NOT NULL,
    [Description] NVARCHAR(MAX),
    [Link] NVARCHAR(500),
    [ImageUrl] NVARCHAR(500),
    [CreatedDate] DATETIME DEFAULT GETUTCDATE(),
    FOREIGN KEY ([ProfileId]) REFERENCES [dbo].[UserProfiles]([Id])
)
GO

-- Index for ProfileId
CREATE INDEX IX_PortfolioItems_ProfileId ON [dbo].[PortfolioItems]([ProfileId])
GO

-- Table for User Skills
CREATE TABLE [dbo].[UserSkills] (
    [Id] NVARCHAR(50) PRIMARY KEY,
    [ProfileId] NVARCHAR(50) NOT NULL,
    [SkillName] NVARCHAR(100) NOT NULL,
    [Level] INT,
    [Endorsements] INT DEFAULT 0,
    [CreatedDate] DATETIME DEFAULT GETUTCDATE(),
    FOREIGN KEY ([ProfileId]) REFERENCES [dbo].[UserProfiles]([Id])
)
GO

-- Index for ProfileId and SkillName
CREATE INDEX IX_UserSkills_ProfileId ON [dbo].[UserSkills]([ProfileId])
GO

PRINT 'Profile tables creation completed successfully.'
GO
