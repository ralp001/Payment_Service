using MassTransit.Mediator;
using Microsoft.AspNetCore.Mvc;
using Payment.Application.Payments.Commands.DisbursePayroll;
using Payment.Application.Payments.Commands.GenerateMonthlyPayroll;
using Payment.Application.Payments.Queries.GetPendingPayroll;
using IMediator = MediatR.IMediator;

[ApiController]
[Route("api/payroll")]
public class PayrollController : ControllerBase
{
    private readonly IMediator mediator;

    public PayrollController(IMediator mediator) => this.mediator = mediator;

    // 1. FOR THE BURSAR: Generate the records
    [HttpPost("generate")]
    public async Task<IActionResult> Generate([FromBody] GenerateMonthlyPayrollCommand command)
    {
        var count = await mediator.Send(command);
        return Ok(new { Message = $"{count} payroll records generated.", Count = count });
    }

    // 2. FOR THE PRINCIPAL: View the list to review
    [HttpGet("pending/{monthYear}")]
    public async Task<ActionResult<List<PendingPayrollDto>>> GetPending(string monthYear)
    {
        var result = await mediator.Send(new GetPendingPayrollQuery(monthYear));
        return Ok(result);
    }

    // 3. FOR THE PRINCIPAL: Authorize the actual payment
    [HttpPost("approve-disburse")]
    public async Task<IActionResult> ApproveAndPay([FromBody] ApproveAndDisbursePayrollCommand command)
    {
        var success = await mediator.Send(command);
        if (!success) return BadRequest("Payroll disbursement failed or no records found.");

        return Ok(new { Message = "Payroll has been successfully disbursed and recorded in ledger." });
    }
}