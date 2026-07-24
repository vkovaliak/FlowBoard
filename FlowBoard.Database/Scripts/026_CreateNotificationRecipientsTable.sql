CREATE TABLE [NotificationRecipients]
(
    [NotificationId]  UNIQUEIDENTIFIER   NOT NULL,
    [UserId]          UNIQUEIDENTIFIER   NOT NULL,
    [IsRead]          BIT                NOT NULL DEFAULT 0,

    CONSTRAINT [PK_NotificationRecipients] PRIMARY KEY ([NotificationId], [UserId]),
    CONSTRAINT [FK_NotificationRecipients_Notification] FOREIGN KEY ([NotificationId]) REFERENCES [Notifications]([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_NotificationRecipients_User] FOREIGN KEY ([UserId]) REFERENCES [Users]([Id]) ON DELETE CASCADE
);