using Microsoft.EntityFrameworkCore;
using SignalRchatAppMCV.Db.Models;

namespace SignalRchatAppMCV.Db;

public class ChatContext(DbContextOptions<ChatContext> options) : DbContext(options)
{
    public DbSet<Message> Messages { get; set; }
}
