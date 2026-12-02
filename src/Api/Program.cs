using Api;
using Application;
using Infrastructure;
using Infrastructure.RealTime;
using MechanicShop.Infrastructure.Data;
using Scalar.AspNetCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddPresentation(builder.Configuration)
    .AddApplication()
    .AddInfrastructure(builder.Configuration);

builder.Host.UseSerilog();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.MapScalarApiReference();

  
}
else
{
    app.UseHsts();
}

  await app.InitialiseDatabaseAsync();

app.UseCoreMiddlewares(builder.Configuration);

app.MapControllers();

app.MapHub<WorkOrderHub>("/hubs/workorders");

app.Run();
