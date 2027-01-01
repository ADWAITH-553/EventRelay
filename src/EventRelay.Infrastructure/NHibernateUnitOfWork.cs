
using EventRelay.Application.Common.Interfaces;
using NHibernate;

namespace EventRelay.Infrastructure.Persistence;

public class NHibernateUnitOfWork : IUnitOfWork
{
    private readonly ISession _session;

    public NHibernateUnitOfWork(ISession session)
    {
        _session = session;
    }

    public Task RunSaveAsync<T>(
        T entity,
        CancellationToken cancellationToken = default)
        where T : class
    {
        return RunSaveInTransactionAsync(
            ct => SaveAsync(entity, ct),
            cancellationToken);
    }

    public async Task RunSaveInTransactionAsync(
        Func<CancellationToken, Task> operation,
        CancellationToken cancellationToken = default)
    {
        EnsureNoActiveTransaction();

        using var transaction = _session.BeginTransaction();

        try
        {
            await operation(cancellationToken);

            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            if (transaction.IsActive)
            {
                await transaction.RollbackAsync(
                    CancellationToken.None);
            }

            throw;
        }
    }

    public async Task<T> RunQueryAsync<T>(
        Func<CancellationToken, Task<T>> operation,
        CancellationToken cancellationToken = default)
    {
        EnsureNoActiveTransaction();

        using var transaction = _session.BeginTransaction();

        try
        {
            var result = await operation(cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            return result;
        }
        catch
        {
            if (transaction.IsActive)
            {
                await transaction.RollbackAsync(
                    CancellationToken.None);
            }

            throw;
        }
    }

    public async Task SaveAsync<T>(
        T entity,
        CancellationToken cancellationToken = default)
        where T : class
    {
        EnsureActiveTransaction();

        await _session.SaveAsync(entity, cancellationToken);
    }

    public async Task DeleteAsync<T>(
        T entity,
        CancellationToken cancellationToken = default)
        where T : class
    {
        EnsureActiveTransaction();

        await _session.DeleteAsync(entity, cancellationToken);
    }

    private void EnsureActiveTransaction()
    {
        if (_session.GetCurrentTransaction()?.IsActive != true)
        {
            throw new InvalidOperationException(
                "An active transaction is required.");
        }
    }

    private void EnsureNoActiveTransaction()
    {
        if (_session.GetCurrentTransaction()?.IsActive == true)
        {
            throw new InvalidOperationException(
                "A transaction is already active.");
        }
    }
}
