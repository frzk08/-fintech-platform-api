using FintechPlatform.Domain.Enums;

namespace FintechPlatform.Domain.Entities;

public class TradeOrder
{
    public Guid Id { get; private set; }
    public string Symbol { get; private set; } = string.Empty;
    public decimal Quantity { get; private set; }
    public decimal Price { get; private set; }
    public TradeStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private TradeOrder() { }

    public static TradeOrder Create(string symbol, decimal quantity, decimal price)
    {
        return new TradeOrder
        {
            Id        = Guid.NewGuid(),
            Symbol    = symbol,
            Quantity  = quantity,
            Price     = price,
            Status    = TradeStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Confirm() => Status = TradeStatus.Confirmed;
    public void Reject()  => Status = TradeStatus.Rejected;
    public void Settle()  => Status = TradeStatus.Settled;
}
