using Microsoft.EntityFrameworkCore;
using Serilog;
using MotivatorBot.DomainServices;
using MotivatorBot.Infrastructure.Extensions;
using MotivatorBot.Infrastructure.Persistence;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddSerilog(cfg => cfg.ReadFrom.Configuration(builder.Configuration));

builder.Services.AddScoped<WeightTrackingService>();
builder.Services.AddScoped<UserRegistrationService>();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
}

await app.RunAsync();
