using FintechPlatform.Application.Interfaces;
using FintechPlatform.Domain.Entities;
using System.Collections.Concurrent;

namespace FintechPlatform.Infrastructure.Repositories;

public class InMemoryTradeOrderRepository : ITradeOrderRepository
{
    private readonly ConcurrentDictionary<Guid, TradeOrder> _store = new();

    public Task<TradeOrder?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        _store.TryGetValue(id, out var order);
        return Task.FromResult(order);
    }

    public Task AddAsync(TradeOrder order, CancellationToken ct = default)
    {
        _store[order.Id] = order;
        return Task.CompletedTask;
    }

    public Task UpdateAsync(TradeOrder order, CancellationToken ct = default)
    {
        _store[order.Id] = order;
        return Task.CompletedTask;
    }
}
