namespace SignalRchatAppMCV.Db.Models;

public class Message
{
    public int Id { get; set; }

    public int UserId { get; init; }

    public required string Content { get; init; }

    public required DateTime Timestamp { get; init; }
}
