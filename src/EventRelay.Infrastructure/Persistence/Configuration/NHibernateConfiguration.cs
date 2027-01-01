using FluentNHibernate.Cfg;
using FluentNHibernate.Cfg.Db;
using NHibernate;
using EventRelay.Infrastructure.Persistence.Mappings;
namespace EventRelay.Infrastructure.Persistence.Configuration;

public static class NHibernateConfiguration
{
    public static ISessionFactory CreateSessionFactory(
        string connectionString)
    {
        var configuration = Fluently.Configure();

        var databaseConfiguration =
           PostgreSQLConfiguration.Standard
           .Dialect<NHibernate.Dialect.PostgreSQL83Dialect>()
           .ConnectionString(connectionString)
           .ShowSql()
           .FormatSql();

        configuration.Database(databaseConfiguration).Mappings(m => m.FluentMappings.AddFromAssemblyOf<CustomerMap>());

        ISessionFactory sessionFactory =
                configuration.BuildSessionFactory();

        return sessionFactory;
    }
}