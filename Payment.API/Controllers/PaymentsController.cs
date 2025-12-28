using MassTransit.Mediator;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Payment.Application.Payments.Commands.CreateRecipient;
using Payment.Application.Payments.Commands.InitializePayment;
using Payment.Application.Payments.Commands.InitiateTransfer;
using Payment.Application.Payments.Commands.PayStaff;
using Payment.Application.Payments.Queries.GetPaymentHistory;
using Payment.Application.Payments.Queries.ResolveBank;
using Payment.Application.Payments.Queries.VerifyPayment;
using Payment.Contracts.Requests;
using IMediator = MediatR.IMediator;

namespace Payment.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentsController(IMediator mediator) : ControllerBase
{
    [HttpPost("initialize")]
    public async Task<IActionResult> Initialize([FromBody] InitiatePaymentRequest request)
    {
        // We just "Send" the command and let MediatR find the Handler
        var result = await mediator.Send(new InitializePaymentCommand(request));
        return Ok(result);
    }

    [HttpGet("verify/{reference}")]
    public async Task<IActionResult> Verify(string reference)
    {
        // We send a Query instead of a Command
        var isSuccess = await mediator.Send(new VerifyPaymentQuery(reference));

        return Ok(new
        {
            reference,
            status = isSuccess ? "Success" : "Failed"
        });
    }
    [HttpGet("resolve-bank")]
    public async Task<IActionResult> ResolveBank([FromQuery] string accountNumber, [FromQuery] string bankCode)
    {
        var accountName = await mediator.Send(new ResolveBankQuery(accountNumber, bankCode));
        return Ok(new { accountName });
    }
    [HttpGet("history")]
    public async Task<IActionResult> GetPaymentHistory()
    {
        // This will send a request to a handler that queries your database
        var history = await mediator.Send(new GetPaymentHistoryQuery());
        return Ok(history);
    }
    [HttpPost("transfer-recipient")]
    public async Task<IActionResult> CreateRecipient([FromBody] CreateRecipientRequest request)
    {
        // Trigger the MediatR flow
        var recipientCode = await mediator.Send(new CreateRecipientCommand(request));

        // Return the RCP_xxxx code
        return Ok(new
        {
            Message = "Transfer recipient created successfully",
            RecipientCode = recipientCode
        });
    }
    [HttpPost("pay-staff")]
    public async Task<IActionResult> PayStaff([FromBody] PayStaffCommand command)
    {
        var result = await mediator.Send(command);
        return result ? Ok("Staff Paid") : BadRequest("Payment Failed");
    }

    [HttpPost("initiate-transfer")]
    public async Task<IActionResult> InitiateTransfer([FromBody] InitiateTransferRequest request)
    {
        var transferCode = await mediator.Send(new InitiateTransferCommand(request));
        return Ok(new { Message = "Transfer initiated successfully", TransferCode = transferCode });
    }
}