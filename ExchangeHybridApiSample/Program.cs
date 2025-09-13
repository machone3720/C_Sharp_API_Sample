using ExchangeHybridApi.Services;
using ExchangeHybridApi.Models;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// Config binding
builder.Services.Configure<GraphOptions>(builder.Configuration.GetSection("Graph"));
builder.Services.Configure<RunbookOptions>(builder.Configuration.GetSection("Runbooks"));

// Services
builder.Services.AddSingleton<IRunbookQueue, InMemoryRunbookQueue>();
builder.Services.AddHostedService<RunbookWorker>();
builder.Services.AddHttpClient();
builder.Services.AddSingleton<GraphMailboxService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

WebApplication app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();