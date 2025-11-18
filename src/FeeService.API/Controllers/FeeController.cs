using FeeService.Application.Commands;
using FeeService.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FeeService.API.Controllers;

[ApiController]
[Route("api/fees")]
public class FeeController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<FeeController> _logger;

    public FeeController(IMediator mediator, ILogger<FeeController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Calculate fee for a transaction
    /// </summary>
    [HttpPost("calculate")]
    [ProducesResponseType(typeof(FeeCalculationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CalculateFee([FromBody] CalculateFeeCommand command)
    {
        try
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "No applicable fee rule found for transaction {TransactionId}", command.TransactionId);
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calculating fee for transaction {TransactionId}", command.TransactionId);
            return StatusCode(500, new { error = "An error occurred while calculating fee" });
        }
    }

    /// <summary>
    /// Get fee calculation details by transaction ID
    /// </summary>
    [HttpGet("transactions/{transactionId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetFeeByTransactionId(Guid transactionId)
    {
        var result = await _mediator.Send(new GetFeeCalculationByTransactionIdQuery(transactionId));
        
        if (result == null)
            return NotFound();

        return Ok(result);
    }

    /// <summary>
    /// Get fee calculations by date range
    /// </summary>
    [HttpGet("calculations")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetFeeCalculationsByDateRange(
        [FromQuery] DateTime from,
        [FromQuery] DateTime to)
    {
        var result = await _mediator.Send(new GetFeeCalculationsByDateRangeQuery(from, to));
        return Ok(result);
    }
}
