
namespace EventRelay.Application.Common.Interfaces;

public interface IUnitOfWork
{
    Task RunSaveAsync<T>(
        T entity,
        CancellationToken cancellationToken = default)
        where T : class;

    Task RunSaveInTransactionAsync(
        Func<CancellationToken, Task> operation,
        CancellationToken cancellationToken = default);

    Task<T> RunQueryAsync<T>(
        Func<CancellationToken, Task<T>> operation,
        CancellationToken cancellationToken = default);

    Task SaveAsync<T>(
        T entity,
        CancellationToken cancellationToken = default)
        where T : class;

    Task DeleteAsync<T>(
        T entity,
        CancellationToken cancellationToken = default)
        where T : class;
}
