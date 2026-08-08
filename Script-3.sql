USE [RuleEngineDb];
GO

-- ============================================================
-- Seed Sample Expressions
-- ============================================================

UPDATE [dbo].[Expressions] SET ExpressionText = REPLACE(ExpressionText, '@', '') WHERE ExpressionText LIKE '%@%';
UPDATE [dbo].[ExpressionParameters] SET ParameterName = REPLACE(ParameterName, '@', '') WHERE ParameterName LIKE '%@%';