-- ============================================================
-- 1. DROP tables from master (if they were created there)
--    Order: children first, then parents
-- ============================================================
USE [master];
GO

-- Drop child tables first
IF OBJECT_ID('dbo.WorkflowExpressionAssociations', 'U') IS NOT NULL DROP TABLE dbo.WorkflowExpressionAssociations;
IF OBJECT_ID('dbo.ExpressionDependencies', 'U') IS NOT NULL DROP TABLE dbo.ExpressionDependencies;
IF OBJECT_ID('dbo.ExpressionVersionHistory', 'U') IS NOT NULL DROP TABLE dbo.ExpressionVersionHistory;
IF OBJECT_ID('dbo.ExpressionParameters', 'U') IS NOT NULL DROP TABLE dbo.ExpressionParameters;
IF OBJECT_ID('dbo.RuleAssociations', 'U') IS NOT NULL DROP TABLE dbo.RuleAssociations;
IF OBJECT_ID('dbo.ExecutionWorkflows', 'U') IS NOT NULL DROP TABLE dbo.ExecutionWorkflows;
IF OBJECT_ID('dbo.Expressions', 'U') IS NOT NULL DROP TABLE dbo.Expressions;
IF OBJECT_ID('dbo.GlobalConstants', 'U') IS NOT NULL DROP TABLE dbo.GlobalConstants;

-- Drop lookup tables
IF OBJECT_ID('dbo.ExpressionCategories', 'U') IS NOT NULL DROP TABLE dbo.ExpressionCategories;
IF OBJECT_ID('dbo.SourceTypes', 'U') IS NOT NULL DROP TABLE dbo.SourceTypes;
IF OBJECT_ID('dbo.OutputTypes', 'U') IS NOT NULL DROP TABLE dbo.OutputTypes;
IF OBJECT_ID('dbo.EngineTypes', 'U') IS NOT NULL DROP TABLE dbo.EngineTypes;
GO

-- ============================================================
-- 2. Create new database (if it doesn't exist)
-- ============================================================
IF DB_ID('RuleEngineDb') IS NULL
BEGIN
    CREATE DATABASE [RuleEngineDb];
END
GO

-- ============================================================
-- 3. Use the new database and create all tables
-- ============================================================
USE [RuleEngineDb];
GO

-- Lookup: EngineTypes
CREATE TABLE [dbo].[EngineTypes] (
    [Id]            INT IDENTITY(1,1)   NOT NULL,
    [Name]          NVARCHAR(100)       NOT NULL,
    [Description]   NVARCHAR(500)       NULL,
    [CreatedDate]   DATETIME2(7)        NOT NULL DEFAULT GETDATE(),
    [CreatedBy]     NVARCHAR(20)        NOT NULL,
    [ModifiedDate]  DATETIME2(7)        NOT NULL DEFAULT GETDATE(),
    [ModifiedBy]    NVARCHAR(20)        NOT NULL,
    CONSTRAINT [PK_EngineTypes] PRIMARY KEY CLUSTERED ([Id]),
    CONSTRAINT [UQ_EngineTypes_Name] UNIQUE ([Name])
);

-- Lookup: OutputTypes
CREATE TABLE [dbo].[OutputTypes] (
    [Id]            INT IDENTITY(1,1)   NOT NULL,
    [Name]          NVARCHAR(100)       NOT NULL,
    [Description]   NVARCHAR(500)       NULL,
    [CreatedDate]   DATETIME2(7)        NOT NULL DEFAULT GETDATE(),
    [CreatedBy]     NVARCHAR(20)        NOT NULL,
    [ModifiedDate]  DATETIME2(7)        NOT NULL DEFAULT GETDATE(),
    [ModifiedBy]    NVARCHAR(20)        NOT NULL,
    CONSTRAINT [PK_OutputTypes] PRIMARY KEY CLUSTERED ([Id]),
    CONSTRAINT [UQ_OutputTypes_Name] UNIQUE ([Name])
);

-- Lookup: SourceTypes
CREATE TABLE [dbo].[SourceTypes] (
    [Id]            INT IDENTITY(1,1)   NOT NULL,
    [Name]          NVARCHAR(100)       NOT NULL,
    [Description]   NVARCHAR(500)       NULL,
    [CreatedDate]   DATETIME2(7)        NOT NULL DEFAULT GETDATE(),
    [CreatedBy]     NVARCHAR(20)        NOT NULL,
    [ModifiedDate]  DATETIME2(7)        NOT NULL DEFAULT GETDATE(),
    [ModifiedBy]    NVARCHAR(20)        NOT NULL,
    CONSTRAINT [PK_SourceTypes] PRIMARY KEY CLUSTERED ([Id]),
    CONSTRAINT [UQ_SourceTypes_Name] UNIQUE ([Name])
);

-- Lookup: ExpressionCategories
CREATE TABLE [dbo].[ExpressionCategories] (
    [Id]            INT IDENTITY(1,1)   NOT NULL,
    [Name]          NVARCHAR(100)       NOT NULL,
    [Description]   NVARCHAR(500)       NULL,
    [CreatedDate]   DATETIME2(7)        NOT NULL DEFAULT GETDATE(),
    [CreatedBy]     NVARCHAR(20)        NOT NULL,
    [ModifiedDate]  DATETIME2(7)        NOT NULL DEFAULT GETDATE(),
    [ModifiedBy]    NVARCHAR(20)        NOT NULL,
    CONSTRAINT [PK_ExpressionCategories] PRIMARY KEY CLUSTERED ([Id]),
    CONSTRAINT [UQ_ExpressionCategories_Name] UNIQUE ([Name])
);

-- Core: Expressions
CREATE TABLE [dbo].[Expressions] (
    [Id]                INT IDENTITY(1,1)   NOT NULL,
    [Name]              NVARCHAR(200)       NOT NULL,
    [Description]       NVARCHAR(MAX)       NULL,
    [ExpressionText]    NVARCHAR(MAX)       NOT NULL,
    [EngineTypeId]      INT                 NOT NULL,
    [OutputTypeId]      INT                 NOT NULL,
    [CategoryId]        INT                 NOT NULL,
    [Version]           INT                 NOT NULL DEFAULT 1,
    [Status]            NVARCHAR(20)        NOT NULL DEFAULT 'Active',
    [IsDeleted]         BIT                 NOT NULL DEFAULT 0,
    [CreatedDate]       DATETIME2(7)        NOT NULL DEFAULT GETDATE(),
    [CreatedBy]         NVARCHAR(20)        NOT NULL,
    [ModifiedDate]      DATETIME2(7)        NOT NULL DEFAULT GETDATE(),
    [ModifiedBy]        NVARCHAR(20)        NOT NULL,
    CONSTRAINT [PK_Expressions] PRIMARY KEY CLUSTERED ([Id]),
    CONSTRAINT [UQ_Expressions_Name] UNIQUE ([Name]),
    CONSTRAINT [FK_Expressions_EngineTypes] FOREIGN KEY ([EngineTypeId]) REFERENCES [dbo].[EngineTypes]([Id]),
    CONSTRAINT [FK_Expressions_OutputTypes] FOREIGN KEY ([OutputTypeId]) REFERENCES [dbo].[OutputTypes]([Id]),
    CONSTRAINT [FK_Expressions_ExpressionCategories] FOREIGN KEY ([CategoryId]) REFERENCES [dbo].[ExpressionCategories]([Id]),
    CONSTRAINT [CK_Expressions_Status] CHECK ([Status] IN ('Active','Inactive','Deprecated'))
);
CREATE NONCLUSTERED INDEX [IX_Expressions_Status] ON [dbo].[Expressions]([Status]) WHERE [IsDeleted] = 0;
CREATE NONCLUSTERED INDEX [IX_Expressions_CategoryId] ON [dbo].[Expressions]([CategoryId]);
CREATE NONCLUSTERED INDEX [IX_Expressions_EngineTypeId] ON [dbo].[Expressions]([EngineTypeId]);

-- Expression Parameters
CREATE TABLE [dbo].[ExpressionParameters] (
    [Id]                INT IDENTITY(1,1)   NOT NULL,
    [ExpressionId]      INT                 NOT NULL,
    [ParameterName]     NVARCHAR(100)       NOT NULL,
    [DataType]          NVARCHAR(200)       NOT NULL,
    [DefaultValue]      NVARCHAR(MAX)       NULL,
    [IsRequired]        BIT                 NOT NULL DEFAULT 0,
    [SortOrder]         INT                 NOT NULL DEFAULT 0,
    [CreatedDate]       DATETIME2(7)        NOT NULL DEFAULT GETDATE(),
    [CreatedBy]         NVARCHAR(20)        NOT NULL,
    [ModifiedDate]      DATETIME2(7)        NOT NULL DEFAULT GETDATE(),
    [ModifiedBy]        NVARCHAR(20)        NOT NULL,
    CONSTRAINT [PK_ExpressionParameters] PRIMARY KEY CLUSTERED ([Id]),
    CONSTRAINT [FK_ExpressionParameters_Expressions] FOREIGN KEY ([ExpressionId]) REFERENCES [dbo].[Expressions]([Id]) ON DELETE CASCADE
);
CREATE NONCLUSTERED INDEX [IX_ExpressionParameters_ExpressionId] ON [dbo].[ExpressionParameters]([ExpressionId]);

-- Expression Dependencies
CREATE TABLE [dbo].[ExpressionDependencies] (
    [Id]                        INT IDENTITY(1,1)   NOT NULL,
    [ExpressionId]              INT                 NOT NULL,
    [DependsOnExpressionId]     INT                 NOT NULL,
    [CreatedDate]               DATETIME2(7)        NOT NULL DEFAULT GETDATE(),
    [CreatedBy]                 NVARCHAR(20)        NOT NULL,
    [ModifiedDate]              DATETIME2(7)        NOT NULL DEFAULT GETDATE(),
    [ModifiedBy]                NVARCHAR(20)        NOT NULL,
    CONSTRAINT [PK_ExpressionDependencies] PRIMARY KEY CLUSTERED ([Id]),
    CONSTRAINT [FK_ExpressionDependencies_Expression] FOREIGN KEY ([ExpressionId]) REFERENCES [dbo].[Expressions]([Id]),
    CONSTRAINT [FK_ExpressionDependencies_DependsOn] FOREIGN KEY ([DependsOnExpressionId]) REFERENCES [dbo].[Expressions]([Id]),
    CONSTRAINT [UQ_ExpressionDependency] UNIQUE ([ExpressionId], [DependsOnExpressionId])
);

-- Expression Version History
CREATE TABLE [dbo].[ExpressionVersionHistory] (
    [Id]                INT IDENTITY(1,1)   NOT NULL,
    [ExpressionId]      INT                 NOT NULL,
    [Version]           INT                 NOT NULL,
    [ExpressionText]    NVARCHAR(MAX)       NOT NULL,
    [ModifiedDate]      DATETIME2(7)        NOT NULL,
    [ModifiedBy]        NVARCHAR(20)        NOT NULL,
    CONSTRAINT [PK_ExpressionVersionHistory] PRIMARY KEY CLUSTERED ([Id]),
    CONSTRAINT [FK_ExpressionVersionHistory_Expressions] FOREIGN KEY ([ExpressionId]) REFERENCES [dbo].[Expressions]([Id])
);
CREATE NONCLUSTERED INDEX [IX_ExpressionVersionHistory_ExpressionId] ON [dbo].[ExpressionVersionHistory]([ExpressionId]);

-- Global Constants
CREATE TABLE [dbo].[GlobalConstants] (
    [Id]            INT IDENTITY(1,1)   NOT NULL,
    [Name]          NVARCHAR(100)       NOT NULL,
    [Value]         NVARCHAR(MAX)       NOT NULL,
    [DataType]      NVARCHAR(200)       NOT NULL,
    [Description]   NVARCHAR(500)       NULL,
    [IsDeleted]     BIT                 NOT NULL DEFAULT 0,
    [CreatedDate]   DATETIME2(7)        NOT NULL DEFAULT GETDATE(),
    [CreatedBy]     NVARCHAR(20)        NOT NULL,
    [ModifiedDate]  DATETIME2(7)        NOT NULL DEFAULT GETDATE(),
    [ModifiedBy]    NVARCHAR(20)        NOT NULL,
    CONSTRAINT [PK_GlobalConstants] PRIMARY KEY CLUSTERED ([Id]),
    CONSTRAINT [UQ_GlobalConstants_Name] UNIQUE ([Name])
);

-- Rule Associations
CREATE TABLE [dbo].[RuleAssociations] (
    [Id]                INT IDENTITY(1,1)   NOT NULL,
    [ExpressionId]      INT                 NOT NULL,
    [EntityType]        NVARCHAR(200)       NOT NULL,
    [EntityId]          NVARCHAR(200)       NOT NULL,
    [IsDeleted]         BIT                 NOT NULL DEFAULT 0,
    [CreatedDate]       DATETIME2(7)        NOT NULL DEFAULT GETDATE(),
    [CreatedBy]         NVARCHAR(20)        NOT NULL,
    [ModifiedDate]      DATETIME2(7)        NOT NULL DEFAULT GETDATE(),
    [ModifiedBy]        NVARCHAR(20)        NOT NULL,
    CONSTRAINT [PK_RuleAssociations] PRIMARY KEY CLUSTERED ([Id]),
    CONSTRAINT [FK_RuleAssociations_Expressions] FOREIGN KEY ([ExpressionId]) REFERENCES [dbo].[Expressions]([Id])
);
CREATE NONCLUSTERED INDEX [IX_RuleAssociations_Entity] ON [dbo].[RuleAssociations]([EntityType], [EntityId]);

-- Execution Workflows
CREATE TABLE [dbo].[ExecutionWorkflows] (
    [Id]                    INT IDENTITY(1,1)   NOT NULL,
    [Name]                  NVARCHAR(200)       NOT NULL,
    [Description]           NVARCHAR(MAX)       NULL,
    [WorkflowDefinition]    NVARCHAR(MAX)       NOT NULL,
    [IsDeleted]             BIT                 NOT NULL DEFAULT 0,
    [CreatedDate]           DATETIME2(7)        NOT NULL DEFAULT GETDATE(),
    [CreatedBy]             NVARCHAR(20)        NOT NULL,
    [ModifiedDate]          DATETIME2(7)        NOT NULL DEFAULT GETDATE(),
    [ModifiedBy]            NVARCHAR(20)        NOT NULL,
    CONSTRAINT [PK_ExecutionWorkflows] PRIMARY KEY CLUSTERED ([Id]),
    CONSTRAINT [UQ_ExecutionWorkflows_Name] UNIQUE ([Name])
);

-- Workflow Expression Associations
CREATE TABLE [dbo].[WorkflowExpressionAssociations] (
    [Id]                INT IDENTITY(1,1)   NOT NULL,
    [WorkflowId]        INT                 NOT NULL,
    [ExpressionId]      INT                 NOT NULL,
    [StepOrder]         INT                 NOT NULL DEFAULT 0,
    [CreatedDate]       DATETIME2(7)        NOT NULL DEFAULT GETDATE(),
    [CreatedBy]         NVARCHAR(20)        NOT NULL,
    [ModifiedDate]      DATETIME2(7)        NOT NULL DEFAULT GETDATE(),
    [ModifiedBy]        NVARCHAR(20)        NOT NULL,
    CONSTRAINT [PK_WorkflowExpressionAssociations] PRIMARY KEY CLUSTERED ([Id]),
    CONSTRAINT [FK_WorkflowExpressionAssociations_Workflow] FOREIGN KEY ([WorkflowId]) REFERENCES [dbo].[ExecutionWorkflows]([Id]),
    CONSTRAINT [FK_WorkflowExpressionAssociations_Expression] FOREIGN KEY ([ExpressionId]) REFERENCES [dbo].[Expressions]([Id]),
    CONSTRAINT [UQ_WorkflowStep] UNIQUE ([WorkflowId], [StepOrder])
);
GO

-- ============================================================
-- 4. Seed lookup data and global constants
-- ============================================================
-- Engine Types
SET IDENTITY_INSERT [dbo].[EngineTypes] ON;
MERGE INTO [dbo].[EngineTypes] AS Target
USING (
    VALUES 
    (1, 'DynamicExpresso', 'C# expression evaluation engine', GETDATE(), 'SYSTEM', GETDATE(), 'SYSTEM'),
    (2, 'MicrosoftRulesEngine', 'Workflow-based rule engine', GETDATE(), 'SYSTEM', GETDATE(), 'SYSTEM')
) AS Source ([Id], [Name], [Description], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy])
ON Target.[Id] = Source.[Id]
WHEN MATCHED THEN 
    UPDATE SET 
        [Name] = Source.[Name],
        [Description] = Source.[Description],
        [ModifiedDate] = Source.[ModifiedDate],
        [ModifiedBy] = Source.[ModifiedBy]
WHEN NOT MATCHED THEN
    INSERT ([Id], [Name], [Description], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy])
    VALUES (Source.[Id], Source.[Name], Source.[Description], Source.[CreatedDate], Source.[CreatedBy], Source.[ModifiedDate], Source.[ModifiedBy]);
SET IDENTITY_INSERT [dbo].[EngineTypes] OFF;

-- Output Types
SET IDENTITY_INSERT [dbo].[OutputTypes] ON;
MERGE INTO [dbo].[OutputTypes] AS Target
USING (
    VALUES 
    (1, 'Boolean', 'True/False result', GETDATE(), 'SYSTEM', GETDATE(), 'SYSTEM'),
    (2, 'Numeric', 'Integer or decimal result', GETDATE(), 'SYSTEM', GETDATE(), 'SYSTEM'),
    (3, 'String', 'Text result', GETDATE(), 'SYSTEM', GETDATE(), 'SYSTEM'),
    (4, 'Object', 'Complex object result', GETDATE(), 'SYSTEM', GETDATE(), 'SYSTEM'),
    (5, 'Collection', 'Collection/enumerable result', GETDATE(), 'SYSTEM', GETDATE(), 'SYSTEM'),
    (6, 'Void', 'No return value', GETDATE(), 'SYSTEM', GETDATE(), 'SYSTEM')
) AS Source ([Id], [Name], [Description], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy])
ON Target.[Id] = Source.[Id]
WHEN MATCHED THEN 
    UPDATE SET 
        [Name] = Source.[Name],
        [Description] = Source.[Description],
        [ModifiedDate] = Source.[ModifiedDate],
        [ModifiedBy] = Source.[ModifiedBy]
WHEN NOT MATCHED THEN
    INSERT ([Id], [Name], [Description], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy])
    VALUES (Source.[Id], Source.[Name], Source.[Description], Source.[CreatedDate], Source.[CreatedBy], Source.[ModifiedDate], Source.[ModifiedBy]);
SET IDENTITY_INSERT [dbo].[OutputTypes] OFF;

-- Source Types
SET IDENTITY_INSERT [dbo].[SourceTypes] ON;
MERGE INTO [dbo].[SourceTypes] AS Target
USING (
    VALUES 
    (1, 'API', 'Triggered via REST/SOAP call', GETDATE(), 'SYSTEM', GETDATE(), 'SYSTEM'),
    (2, 'UI', 'Triggered from user interface', GETDATE(), 'SYSTEM', GETDATE(), 'SYSTEM'),
    (3, 'Scheduled', 'Triggered on schedule', GETDATE(), 'SYSTEM', GETDATE(), 'SYSTEM'),
    (4, 'Webhook', 'Triggered by external webhook', GETDATE(), 'SYSTEM', GETDATE(), 'SYSTEM'),
    (5, 'Test', 'Test execution', GETDATE(), 'SYSTEM', GETDATE(), 'SYSTEM')
) AS Source ([Id], [Name], [Description], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy])
ON Target.[Id] = Source.[Id]
WHEN MATCHED THEN 
    UPDATE SET 
        [Name] = Source.[Name],
        [Description] = Source.[Description],
        [ModifiedDate] = Source.[ModifiedDate],
        [ModifiedBy] = Source.[ModifiedBy]
WHEN NOT MATCHED THEN
    INSERT ([Id], [Name], [Description], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy])
    VALUES (Source.[Id], Source.[Name], Source.[Description], Source.[CreatedDate], Source.[CreatedBy], Source.[ModifiedDate], Source.[ModifiedBy]);
SET IDENTITY_INSERT [dbo].[SourceTypes] OFF;

-- Expression Categories
SET IDENTITY_INSERT [dbo].[ExpressionCategories] ON;
MERGE INTO [dbo].[ExpressionCategories] AS Target
USING (
    VALUES 
    (1, 'Validation', 'Rules that validate data', GETDATE(), 'SYSTEM', GETDATE(), 'SYSTEM'),
    (2, 'Calculation', 'Rules that compute values', GETDATE(), 'SYSTEM', GETDATE(), 'SYSTEM'),
    (3, 'Transformation', 'Data mapping/transformation', GETDATE(), 'SYSTEM', GETDATE(), 'SYSTEM'),
    (4, 'Workflow', 'Multi-step orchestration', GETDATE(), 'SYSTEM', GETDATE(), 'SYSTEM'),
    (5, 'Filter', 'Collection filtering logic', GETDATE(), 'SYSTEM', GETDATE(), 'SYSTEM')
) AS Source ([Id], [Name], [Description], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy])
ON Target.[Id] = Source.[Id]
WHEN MATCHED THEN 
    UPDATE SET 
        [Name] = Source.[Name],
        [Description] = Source.[Description],
        [ModifiedDate] = Source.[ModifiedDate],
        [ModifiedBy] = Source.[ModifiedBy]
WHEN NOT MATCHED THEN
    INSERT ([Id], [Name], [Description], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy])
    VALUES (Source.[Id], Source.[Name], Source.[Description], Source.[CreatedDate], Source.[CreatedBy], Source.[ModifiedDate], Source.[ModifiedBy]);
SET IDENTITY_INSERT [dbo].[ExpressionCategories] OFF;

-- Global Constants
SET IDENTITY_INSERT [dbo].[GlobalConstants] ON;
MERGE INTO [dbo].[GlobalConstants] AS Target
USING (
    VALUES 
    (1, 'DefaultTaxRate', '0.07', 'System.Decimal', 'Default tax rate', 0, GETDATE(), 'SYSTEM', GETDATE(), 'SYSTEM'),
    (2, 'MaxOrderAmount', '10000', 'System.Decimal', 'Maximum allowed order amount', 0, GETDATE(), 'SYSTEM', GETDATE(), 'SYSTEM')
) AS Source ([Id], [Name], [Value], [DataType], [Description], [IsDeleted], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy])
ON Target.[Id] = Source.[Id]
WHEN MATCHED THEN 
    UPDATE SET 
        [Value] = Source.[Value],
        [DataType] = Source.[DataType],
        [Description] = Source.[Description],
        [ModifiedDate] = Source.[ModifiedDate],
        [ModifiedBy] = Source.[ModifiedBy]
WHEN NOT MATCHED THEN
    INSERT ([Id], [Name], [Value], [DataType], [Description], [IsDeleted], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy])
    VALUES (Source.[Id], Source.[Name], Source.[Value], Source.[DataType], Source.[Description], Source.[IsDeleted], Source.[CreatedDate], Source.[CreatedBy], Source.[ModifiedDate], Source.[ModifiedBy]);
SET IDENTITY_INSERT [dbo].[GlobalConstants] OFF;
GO

PRINT 'Database RuleEngineDb created and all tables seeded successfully.';