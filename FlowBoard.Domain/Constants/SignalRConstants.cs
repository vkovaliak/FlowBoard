namespace FlowBoard.Domain.Constants;

public static class HubRoutes
{
    public const string Comments = "/hubs/comments";
    public const string Boards = "/hubs/boards";
    public const string Notifications = "/hubs/notifications";
}

public static class HubMethods
{
    public const string CommentUpdated = "CommentUpdated";
    public const string BoardUpdated = "BoardUpdated";
    public const string NotificationReceived = "NotificationReceived";

    public const string UserOnline = "UserOnline";
    public const string UserOffline = "UserOffline";
    public const string OnlineUsers = "OnlineUsers";
}