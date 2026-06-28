using MediatR;
using Microsoft.AspNetCore.Mvc;
using FintechPlatform.Application.Commands.CreateTradeOrder;
using FintechPlatform.Application.Queries.GetTradeOrder;

namespace FintechPlatform.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TradeOrdersController : ControllerBase
{
    private readonly IMediator _mediator;

    public TradeOrdersController(IMediator mediator) => _mediator = mediator;

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTradeOrderCommand command)
    {
        var id = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _mediator.Send(new GetTradeOrderQuery(id));
        return result is null ? NotFound() : Ok(result);
    }
}
