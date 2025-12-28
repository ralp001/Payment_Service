using MediatR;
using Microsoft.AspNetCore.Mvc;
using Payment.Application.Payments.Commands.ProcessWebhook;

namespace Payment.Api.Controllers;

[ApiController]
[Route("api/webhooks")]
public class WebhooksController(IMediator mediator) : ControllerBase
{
    [HttpPost("paystack")]
    public async Task<IActionResult> PaystackWebhook()
    {
        var signature = Request.Headers["x-paystack-signature"].ToString();

        using var reader = new StreamReader(Request.Body);
        var jsonBody = await reader.ReadToEndAsync();

        // This sends the raw data to the Handler
        await mediator.Send(new ProcessPaystackWebhookCommand(jsonBody, signature));

        return Ok();
    }
}