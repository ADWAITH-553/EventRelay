using System.Reflection;
using DbUp;

var connectionString =
    Environment.GetEnvironmentVariable(
        "EVENTRELAY_MIGRATION_CONNECTION_STRING");

if (string.IsNullOrWhiteSpace(connectionString))
{
    Console.Error.WriteLine(
        "Migration connection string is missing.");

    return 1;
}

var upgrader = DeployChanges.To
    .PostgresqlDatabase(connectionString)
    .WithScriptsEmbeddedInAssembly(
        Assembly.GetExecutingAssembly())
    .WithTransactionPerScript()
    .LogToConsole()
    .Build();

var result = upgrader.PerformUpgrade();

if (!result.Successful)
{
    Console.Error.WriteLine(result.Error);

    return 1;
}

Console.WriteLine(
    "Database migrations completed successfully.");

return 0;