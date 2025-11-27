using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
[ApiController]
public class ChatApiController : ControllerBase
{
    [HttpGet("users")]
    public IActionResult Users()
    {
        var users = new[]{
            new { id=1, name="Dianne Russell", avatar="https://randomuser.me/api/portraits/men/1.jpg", lastMessage="You: Done 👍" },
            new { id=2, name="Devon Lane", avatar="https://randomuser.me/api/portraits/women/2.jpg", lastMessage="I'll make sure the team is aligned..." }
        };
        return Ok(users);
    }

    [HttpGet("messages/{userId}")]
    public IActionResult Messages(int userId)
    {
        var messages = new[]{
            new { sender="received", text="Hey there! How’s everything going?" },
            new { sender="sent", text="All good! Working on the project updates 😄" },
            new { sender="received", text="That’s great! Don’t forget to send the report later." },
            new { sender="sent", text="Sure thing 👍" }
        };
        return Ok(messages);
    }

    [HttpPost("send")]
    public IActionResult Send([FromBody] dynamic msg)
    {
        Console.WriteLine(msg);
        return Ok();
    }
}
