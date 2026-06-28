using MediatR;

namespace FintechPlatform.Application.Commands.CreateTradeOrder;

public record CreateTradeOrderCommand(
    string Symbol,
    decimal Quantity,
    decimal Price
) : IRequest<Guid>;
