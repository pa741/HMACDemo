using Microsoft.AspNetCore.Mvc;
using HMACDemo.Filters;

namespace HMACDemo.Controllers;

[ApiController]
[Route("[controller]")]
public class WebhookController : ControllerBase
{
    private readonly ILogger<WebhookController> _logger;

    public WebhookController(ILogger<WebhookController> logger)
    {
        _logger = logger;
    }

    [HttpPost]
    [HmacAuthentication]
    public IActionResult ReceiveWebhook([FromBody] WebhookPayload payload)
    {
     
        return Ok(new
        {
            status = "success",
            message = "Webhook received and validated successfully",
            receivedAt = DateTime.UtcNow,
            eventType = payload.EventType
        });
    }

 
}

public class WebhookPayload
{
    public string EventType { get; set; } = string.Empty;
    public string Data { get; set; } = string.Empty;
    public Dictionary<string, object>? Metadata { get; set; }
}
