
namespace EventRelay.Domain.Customers.Repositories;

public interface ICustomerRepository
{
    Task<Customer?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<Customer?> GetByEmailAsync(
        string email,
        CancellationToken cancellationToken = default);
}
