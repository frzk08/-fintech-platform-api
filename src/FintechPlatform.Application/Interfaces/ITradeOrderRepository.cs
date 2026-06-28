using FintechPlatform.Domain.Entities;

namespace FintechPlatform.Application.Interfaces;

public interface ITradeOrderRepository
{
    Task<TradeOrder?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task AddAsync(TradeOrder order, CancellationToken ct = default);
    Task UpdateAsync(TradeOrder order, CancellationToken ct = default);
}
