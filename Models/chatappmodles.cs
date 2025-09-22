namespace SignalRchatAppMCV.Models
{
    public class Chatappmodles
    {
        public class User
        {
            public int Id { get; set; }
            public string Email { get; set; } = string.Empty;
            public string PasswordHash { get; set; } = string.Empty;
            public int StorageLimit { get; set; }
            public int PlanId { get; set; }

            public List<Message> Messages { get; set; } = new();
        }

        public class Message
        {
            public int Id { get; set; }
            public int UserId { get; set; }
            public User? User { get; set; }
            public string Content { get; set; } = string.Empty;
            public DateTime Timestamp { get; set; } = DateTime.UtcNow;
            public int? ChatRoomId { get; set; }
            public ChatRoom? ChatRoom { get; set; }
        }

        public class ChatRoom
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public List<Message> Messages { get; set; } = new();
        }
    }
}
