-- Script: 002_registration.sql
-- Purpose: Create user registration tracking tables
-- Version: 1.0.0
-- Date: April 4, 2026

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Table for User Registrations
CREATE TABLE [dbo].[UserRegistrations] (
    [Id] NVARCHAR(50) PRIMARY KEY,
    [UserId] NVARCHAR(50) NOT NULL,
    [Email] NVARCHAR(255) NOT NULL,
    [PhoneNumber] NVARCHAR(20),
    [FirstName] NVARCHAR(100),
    [LastName] NVARCHAR(100),
    [MiddleName] NVARCHAR(100),
    [DateOfBirth] DATE,
    [Country] NVARCHAR(100),
    [State] NVARCHAR(100),
    [City] NVARCHAR(100),
    [PostalCode] NVARCHAR(20),
    [StreetAddress] NVARCHAR(500),
    [CurrentStep] INT DEFAULT 1,
    [CompletionPercentage] INT DEFAULT 0,
    [IsEmailVerified] BIT DEFAULT 0,
    [IsPhoneVerified] BIT DEFAULT 0,
    [RegistrationStartDate] DATETIME DEFAULT GETUTCDATE(),
    [RegistrationCompletionDate] DATETIME,
    [RegistrationStatus] NVARCHAR(50) DEFAULT 'InProgress',
    [CreatedDate] DATETIME DEFAULT GETUTCDATE(),
    [UpdatedDate] DATETIME,
    FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users]([Id])
)
GO

-- Index for UserId
CREATE INDEX IX_UserRegistrations_UserId ON [dbo].[UserRegistrations]([UserId])
GO

-- Index for Status and Completion
CREATE INDEX IX_UserRegistrations_Status ON [dbo].[UserRegistrations]([RegistrationStatus], [CompletionPercentage])
GO

PRINT 'Registration table creation completed successfully.'
GO
