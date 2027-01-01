using EventRelay.Domain.Customers;
using FluentNHibernate.Mapping;

namespace EventRelay.Infrastructure.Persistence.Mappings;

public class CustomerMap : ClassMap<Customer>
{
    public CustomerMap()
    {
        Schema("public");
        Table("customers");

        Id(x => x.Id)
            .Column("id")
            .GeneratedBy.Assigned();

        Map(x => x.Name)
            .Column("name")
            .Length(200)
            .Not.Nullable();

        Map(x => x.Email)
            .Column("email")
            .Length(255)
            .Not.Nullable();

        Map(x => x.IsActive)
            .Column("is_active")
            .Not.Nullable();

        Map(x => x.CreatedAt)
            .Column("created_at")
            .CustomType("UtcDateTime")
            .Not.Nullable();

        Map(x => x.UpdatedAt)
            .Column("updated_at")
            .CustomType("UtcDateTime")
            .Not.Nullable();
    }
}