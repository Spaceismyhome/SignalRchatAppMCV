using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SignalRchatAppMCV.Data;
using SignalRchatAppMCV.Models;
using Microsoft.EntityFrameworkCore;

namespace SignalRchatAppMCV.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MessagesController : ControllerBase
    {
        private readonly ChatContext _context;
        public MessagesController(ChatContext context)
        {
            _context = context;
        }

        [HttpGet("{userId}")]
        public async Task<IActionResult> GetMessages(int userId)
        {
            var messages = await _context.Messages
                .Where(m => m.UserId == userId)
                .OrderByDescending(m => m.Timestamp)
                .ToListAsync();
            return Ok(messages);
        }
        
    }
}
