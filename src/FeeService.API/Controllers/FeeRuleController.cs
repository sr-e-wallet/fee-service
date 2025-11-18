using FeeService.Application.Commands;
using FeeService.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FeeService.API.Controllers;

[ApiController]
[Route("api/fee-rules")]
public class FeeRuleController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<FeeRuleController> _logger;

    public FeeRuleController(IMediator mediator, ILogger<FeeRuleController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Get all fee rules
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllFeeRules()
    {
        var result = await _mediator.Send(new GetAllFeeRulesQuery());
        return Ok(result);
    }

    /// <summary>
    /// Get active fee rules
    /// </summary>
    [HttpGet("active")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetActiveFeeRules()
    {
        var result = await _mediator.Send(new GetActiveFeeRulesQuery());
        return Ok(result);
    }

    /// <summary>
    /// Get fee rule by ID
    /// </summary>
    [HttpGet("{ruleId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetFeeRuleById(Guid ruleId)
    {
        var result = await _mediator.Send(new GetFeeRuleByIdQuery(ruleId));
        
        if (result == null)
            return NotFound();

        return Ok(result);
    }

    /// <summary>
    /// Create a new fee rule
    /// </summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateFeeRule([FromBody] CreateFeeRuleCommand command)
    {
        try
        {
            var ruleId = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetFeeRuleById), new { ruleId }, new { id = ruleId });
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Invalid fee rule data");
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating fee rule");
            return StatusCode(500, new { error = "An error occurred while creating fee rule" });
        }
    }

    /// <summary>
    /// Update an existing fee rule
    /// </summary>
    [HttpPut("{ruleId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateFeeRule(Guid ruleId, [FromBody] UpdateFeeRuleCommand command)
    {
        if (ruleId != command.RuleId)
            return BadRequest(new { error = "Rule ID mismatch" });

        try
        {
            var result = await _mediator.Send(command);
            
            if (!result)
                return NotFound();

            return Ok(new { message = "Fee rule updated successfully" });
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Invalid fee rule data");
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating fee rule {RuleId}", ruleId);
            return StatusCode(500, new { error = "An error occurred while updating fee rule" });
        }
    }

    /// <summary>
    /// Activate a fee rule
    /// </summary>
    [HttpPut("{ruleId}/activate")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ActivateFeeRule(Guid ruleId)
    {
        var result = await _mediator.Send(new ActivateFeeRuleCommand(ruleId));
        
        if (!result)
            return NotFound();

        return Ok(new { message = "Fee rule activated successfully" });
    }

    /// <summary>
    /// Deactivate a fee rule
    /// </summary>
    [HttpPut("{ruleId}/deactivate")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeactivateFeeRule(Guid ruleId)
    {
        var result = await _mediator.Send(new DeactivateFeeRuleCommand(ruleId));
        
        if (!result)
            return NotFound();

        return Ok(new { message = "Fee rule deactivated successfully" });
    }

    /// <summary>
    /// Delete a fee rule
    /// </summary>
    [HttpDelete("{ruleId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> DeleteFeeRule(Guid ruleId)
    {
        await _mediator.Send(new DeleteFeeRuleCommand(ruleId));
        return Ok(new { message = "Fee rule deleted successfully" });
    }
}
