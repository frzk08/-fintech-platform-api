using FintechPlatform.Application.Interfaces;
using FintechPlatform.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(
        typeof(FintechPlatform.Application.Commands.CreateTradeOrder.CreateTradeOrderCommand).Assembly));
builder.Services.AddSingleton<ITradeOrderRepository, InMemoryTradeOrderRepository>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.UseAuthorization();
app.MapControllers();
app.Run();
