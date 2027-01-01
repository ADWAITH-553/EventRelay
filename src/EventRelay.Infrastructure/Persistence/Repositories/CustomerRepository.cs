
using EventRelay.Domain.Customers;
using EventRelay.Domain.Customers.Repositories;
using NHibernate;
using NHibernate.Linq;

namespace EventRelay.Infrastructure.Persistence.Repositories;

public class CustomerRepository : ICustomerRepository
{
    private readonly ISession _session;

    public CustomerRepository(ISession session)
    {
        _session = session;
    }

    public async Task<Customer?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _session.GetAsync<Customer>(
            id, cancellationToken);
    }

    public async Task<Customer?> GetByEmailAsync(
        string email,
        CancellationToken cancellationToken = default)
    {
        return await _session.Query<Customer>()
            .FirstOrDefaultAsync(
                x => x.Email == email,
                cancellationToken);
    }
}
