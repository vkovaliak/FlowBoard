CREATE TABLE [Notifications]
(
    [Id]           UNIQUEIDENTIFIER   NOT NULL PRIMARY KEY,
    [Type]         INT                NOT NULL,
    [BoardId]      UNIQUEIDENTIFIER   NULL,
    [CardId]       UNIQUEIDENTIFIER   NULL,
    [Message]      NVARCHAR(500)      NOT NULL,
    [TriggeredBy]  UNIQUEIDENTIFIER   NULL,
    [CreatedAt]    DATETIME2          NOT NULL DEFAULT GETUTCDATE()
);