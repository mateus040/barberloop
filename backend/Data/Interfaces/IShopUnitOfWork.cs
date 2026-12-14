namespace Cadeira.Data.Interfaces;

public interface IShopUnitOfWork
{
    Task SaveChangesAsync(CancellationToken ct);
    Task InTransactionAsync(Guid shopId, Func<Task> work, CancellationToken ct);
    Task<T> InTransactionAsync<T>(Guid shopId, Func<Task<T>> work, CancellationToken ct);
}
