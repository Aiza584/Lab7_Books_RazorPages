IF DB_ID('BMS_Db1') IS NULL
BEGIN
    CREATE DATABASE [BMS_Db1];
END
GO

USE [BMS_Db1];
GO

IF OBJECT_ID('dbo.books', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[books]
    (
        [Id] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
        [title] NVARCHAR(50) NULL,
        [author] NVARCHAR(50) NULL,
        [description] NVARCHAR(50) NULL,
        [publisher] NVARCHAR(50) NULL,
        [status] NVARCHAR(50) NULL,
        [category] NVARCHAR(50) NULL
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM [dbo].[books])
BEGIN
    INSERT INTO [dbo].[books] ([title], [author], [description], [publisher], [status], [category]) VALUES
    (N'Introduction to Programming', N'Naveed A Malik', N'Introduction to Programming description', N'Virtual University', N'Available', N'Computer Science'),
    (N'Clean Code', N'Robert C. Martin', N'Agile software craftsmanship', N'Prentice Hall', N'Available', N'Software Engineering');
END
GO
