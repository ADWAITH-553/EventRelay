using FluentNHibernate.Cfg;
using FluentNHibernate.Cfg.Db;
using NHibernate;

namespace EventRelay.Infrastructure.Persistence.Configuration;

public static class NHibernateConfiguration
{
    public static ISessionFactory CreateSessionFactory(
        string connectionString)
    {
        var configuration = Fluently.Configure();

        var databaseConfiguration =
               PostgreSQLConfiguration.Standard
               .ConnectionString(connectionString);

        configuration.Database(databaseConfiguration).Mappings(m => { });

        ISessionFactory sessionFactory =
                configuration.BuildSessionFactory();

        return sessionFactory;
    }
}