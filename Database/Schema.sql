-- StudySpace application tables (run AFTER the app has created the Identity tables, or just let the app run this itself).
-- Generated from Data/DatabaseInitializer.cs

IF OBJECT_ID(N'dbo.StudyTasks', N'U') IS NULL
CREATE TABLE dbo.StudyTasks (
    Id          INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_StudyTasks PRIMARY KEY,
    UserId      NVARCHAR(450)  NOT NULL,
    Title       NVARCHAR(150)  NOT NULL,
    Description NVARCHAR(1000) NULL,
    Subject     NVARCHAR(60)   NULL,
    Priority    NVARCHAR(10)   NOT NULL CONSTRAINT DF_StudyTasks_Priority DEFAULT 'Medium',
    DueDate     DATE           NULL,
    IsCompleted BIT            NOT NULL CONSTRAINT DF_StudyTasks_IsCompleted DEFAULT 0,
    CreatedAt   DATETIME2      NOT NULL CONSTRAINT DF_StudyTasks_CreatedAt DEFAULT SYSDATETIME(),
    CompletedAt DATETIME2      NULL,
    CONSTRAINT CK_StudyTasks_Priority CHECK (Priority IN ('Low','Medium','High')),
    CONSTRAINT FK_StudyTasks_Users FOREIGN KEY (UserId) REFERENCES dbo.AspNetUsers(Id) ON DELETE CASCADE,
    INDEX IX_StudyTasks_UserId NONCLUSTERED (UserId)
);

IF OBJECT_ID(N'dbo.StudyNotes', N'U') IS NULL
CREATE TABLE dbo.StudyNotes (
    Id        INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_StudyNotes PRIMARY KEY,
    UserId    NVARCHAR(450)  NOT NULL,
    Title     NVARCHAR(150)  NOT NULL,
    Content   NVARCHAR(MAX)  NULL,
    Category  NVARCHAR(60)   NULL,
    CreatedAt DATETIME2      NOT NULL CONSTRAINT DF_StudyNotes_CreatedAt DEFAULT SYSDATETIME(),
    UpdatedAt DATETIME2      NOT NULL CONSTRAINT DF_StudyNotes_UpdatedAt DEFAULT SYSDATETIME(),
    CONSTRAINT FK_StudyNotes_Users FOREIGN KEY (UserId) REFERENCES dbo.AspNetUsers(Id) ON DELETE CASCADE,
    INDEX IX_StudyNotes_UserId NONCLUSTERED (UserId)
);

IF OBJECT_ID(N'dbo.StudySessions', N'U') IS NULL
CREATE TABLE dbo.StudySessions (
    Id              INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_StudySessions PRIMARY KEY,
    UserId          NVARCHAR(450) NOT NULL,
    TaskId          INT           NULL,
    DurationMinutes INT           NOT NULL,
    CompletedAt     DATETIME2     NOT NULL CONSTRAINT DF_StudySessions_CompletedAt DEFAULT SYSDATETIME(),
    CONSTRAINT CK_StudySessions_Duration CHECK (DurationMinutes BETWEEN 1 AND 180),
    CONSTRAINT FK_StudySessions_Users FOREIGN KEY (UserId) REFERENCES dbo.AspNetUsers(Id) ON DELETE CASCADE,
    CONSTRAINT FK_StudySessions_Tasks FOREIGN KEY (TaskId) REFERENCES dbo.StudyTasks(Id),
    INDEX IX_StudySessions_UserId NONCLUSTERED (UserId, CompletedAt)
);
