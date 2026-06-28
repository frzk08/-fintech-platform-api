using MediatR;
using FintechPlatform.Domain.Entities;

namespace FintechPlatform.Application.Queries.GetTradeOrder;

public record GetTradeOrderQuery(Guid Id) : IRequest<TradeOrder?>;
