using Microsoft.EntityFrameworkCore;
using Serilog;
using TopJobsAlert.Application;
using TopJobsAlert.Infrastructure;
using TopJobsAlert.Infrastructure.Data;
using TopJobsAlert.Infrastructure.Services;
using TopJobsAlert.API.Middleware;
using Hangfire;
using Hangfire.PostgreSql;

var builder = WebApplication.CreateBuilder(args);

// Serilog
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .CreateLogger();

builder.Host.UseSerilog();

// Add layers
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
// Hangfire
var hangfireConn = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddHangfire(configuration =>
{
    configuration.UsePostgreSqlStorage(hangfireConn);
});
builder.Services.AddHangfireServer();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
        policy.WithOrigins(builder.Configuration["Cors:AllowedOrigins"] ?? "http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials());
});

builder.Services.AddControllers();
builder.Services.AddHealthChecks();

var app = builder.Build();

// Seed database
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await context.Database.MigrateAsync();
    await DataSeeder.SeedAsync(context);
}

// Register recurring jobs for existing active triggers
using (var scope = app.Services.CreateScope())
{
    var recurringJobManager = scope.ServiceProvider.GetRequiredService<IRecurringJobManager>();
    var triggerRepo = scope.ServiceProvider.GetRequiredService<TopJobsAlert.Domain.Interfaces.ITriggerRepository>();
    var triggers = await triggerRepo.GetActiveTriggersAsync();
    foreach (var t in triggers)
    {
        try
        {
            RecurringJob.AddOrUpdate<TriggerProcessor>(t.Id.ToString(), p => p.ProcessTrigger(t.Id), t.CronExpression);
        }
        catch (Exception ex)
        {
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
            logger.LogError(ex, "Failed to register recurring job for trigger {TriggerId}", t.Id);
        }
    }
}

// Middleware pipeline
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseSerilogRequestLogging();
app.UseHttpsRedirection();
app.UseCors("AllowAngular");
app.UseAuthentication();
app.UseAuthorization();
app.UseHangfireDashboard();
app.MapControllers();
app.MapHealthChecks("/health");

app.Run();
