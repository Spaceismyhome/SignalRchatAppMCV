using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SignalRchatAppMCV.Db;

namespace SignalRchatAppMCV.Controllers;

[ApiController]
[Route("api/messages")]
public class MessagesController(ChatContext _context) : ControllerBase
{
    [HttpGet("{userId}")]
    public async Task<IActionResult> GetMessages(int userId)
    {
        var messages = await _context.Messages
            .Where(m => m.UserId == userId)
            .OrderByDescending(m => m.Timestamp)
            .Select(m => new
            {
                user = m.Id,
                message = m.Content,
            })
            .ToListAsync();

        return Ok(messages);
    }
}
