using Microsoft.AspNetCore.SignalR;
using SignalRchatAppMCV.Db;
using SignalRchatAppMCV.Db.Models;

namespace SignalRchatAppMCV.Hubs
{
    public class ChatHub(ChatContext _context) : Hub
    {
        public async Task SendMessage(string user, string message)
        {
            var messageEntity = new Message
            {
                UserId = 1, // Replace with actual user ID
                Content = message,
                Timestamp = DateTime.UtcNow
            };

            _context.Messages.Add(messageEntity);
            await _context.SaveChangesAsync();

            await Clients.All.SendAsync("ReceiveMessage", user, message);
        }
    }
}
