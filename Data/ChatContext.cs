using Microsoft.EntityFrameworkCore;
using static SignalRchatAppMCV.Models.Chatappmodles;


namespace SignalRchatAppMCV.Data
{
    public class ChatContext: DbContext
    {
            public ChatContext(DbContextOptions<ChatContext> options) : base(options)
            {
            }

        public DbSet<User> Users { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<ChatRoom> ChatRooms { get; set; }
    }
}
