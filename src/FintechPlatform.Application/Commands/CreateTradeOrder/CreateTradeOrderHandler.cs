using MediatR;
using FintechPlatform.Application.Interfaces;
using FintechPlatform.Domain.Entities;

namespace FintechPlatform.Application.Commands.CreateTradeOrder;

public class CreateTradeOrderHandler : IRequestHandler<CreateTradeOrderCommand, Guid>
{
    private readonly ITradeOrderRepository _repository;

    public CreateTradeOrderHandler(ITradeOrderRepository repository)
        => _repository = repository;

    public async Task<Guid> Handle(CreateTradeOrderCommand request, CancellationToken ct)
    {
        var order = TradeOrder.Create(request.Symbol, request.Quantity, request.Price);
        await _repository.AddAsync(order, ct);
        return order.Id;
    }
}
