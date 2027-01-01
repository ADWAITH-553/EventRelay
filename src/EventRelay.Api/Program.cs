
using EventRelay.Infrastructure.Persistence.Configuration;
using NHibernate;
using EventRelay.Application.Common.Interfaces;
using EventRelay.Infrastructure.Persistence;
using EventRelay.Domain.Customers.Repositories;
using EventRelay.Infrastructure.Persistence.Repositories;
using EventRelay.Application;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddHealthChecks();
builder.Services.AddApplication();
// Database connection string
var connectionString = builder.Configuration
    .GetConnectionString("EventRelay")
    ?? throw new InvalidOperationException(
        "EventRelay connection string is missing.");

// Register NHibernate SessionFactory
builder.Services.AddSingleton<ISessionFactory>(_ =>
    NHibernateConfiguration.CreateSessionFactory(
        connectionString));

// Register NHibernate Session
builder.Services.AddScoped<NHibernate.ISession>(provider =>
    provider.GetRequiredService<ISessionFactory>()
        .OpenSession());

builder.Services.AddScoped<IUnitOfWork,
    EventRelay.Infrastructure.Persistence.NHibernateUnitOfWork>();
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();

var app = builder.Build();

app.MapControllers();

// Application health check
app.MapHealthChecks("/health");

// Database health check
app.MapGet("/health/database", async (
    NHibernate.ISession session) =>
{
    using var transaction = session.BeginTransaction();

    var result = await session
        .CreateSQLQuery("SELECT 1")
        .UniqueResultAsync<int>();

    await transaction.CommitAsync();

    return Results.Ok(new
    {
        Database = "PostgreSQL",
        Connected = result == 1
    });
});

app.Run();

public partial class Program { }
