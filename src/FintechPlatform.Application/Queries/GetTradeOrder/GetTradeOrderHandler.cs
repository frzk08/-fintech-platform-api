using MediatR;
using FintechPlatform.Application.Interfaces;
using FintechPlatform.Domain.Entities;

namespace FintechPlatform.Application.Queries.GetTradeOrder;

public class GetTradeOrderHandler : IRequestHandler<GetTradeOrderQuery, TradeOrder?>
{
    private readonly ITradeOrderRepository _repository;

    public GetTradeOrderHandler(ITradeOrderRepository repository)
        => _repository = repository;

    public async Task<TradeOrder?> Handle(GetTradeOrderQuery request, CancellationToken ct)
        => await _repository.GetByIdAsync(request.Id, ct);
}
