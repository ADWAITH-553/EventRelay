using EventRelay.Infrastructure.Persistence.Configuration;
using NHibernate;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddHealthChecks();

var connectionString = builder.Configuration
    .GetConnectionString("EventRelay")
    ?? throw new InvalidOperationException(
        "EventRelay connection string is missing.");

builder.Services.AddSingleton<ISessionFactory>(_ =>
    NHibernateConfiguration.CreateSessionFactory(
        connectionString));

builder.Services.AddScoped<NHibernate.ISession>(provider =>
    provider.GetRequiredService<ISessionFactory>()
        .OpenSession());


var parsedConnectionString =
    new Npgsql.NpgsqlConnectionStringBuilder(
        connectionString);

var app = builder.Build();  

app.MapControllers();
app.MapHealthChecks("/health");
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