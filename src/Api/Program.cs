using Api;
using Application;
using Infrastructure;
using Infrastructure.RealTime;
using Infrastructure.Settings;
using MechanicShop.Infrastructure.Data;
using Scalar.AspNetCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

 builder.Services.Configure<AppSettings>(builder.Configuration.GetSection("AppSettings"));

            var appSettings = builder.Configuration.GetSection("AppSettings").Get<AppSettings>()!;

            builder.Services.AddCors(options => options.AddPolicy(
                appSettings.CorsPolicyName,
                policy => policy
                    // .WithOrigins(appSettings.AllowedOrigins!)
                    .WithOrigins( ["http://localhost:3500", "https://nice-forest-00ee82100.6.azurestaticapps.net"])
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials()));

builder.Services
    .AddPresentation(builder.Configuration)
    .AddApplication()
    .AddInfrastructure(builder.Configuration);

builder.Host.UseSerilog();

var app = builder.Build();
await app.InitialiseDatabaseAsync();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.MapScalarApiReference();

  
}
else
{
    app.UseHsts();
}



app.UseCoreMiddlewares(builder.Configuration);

app.MapControllers();

app.MapHub<WorkOrderHub>("/hubs/workorders");

app.Run();
