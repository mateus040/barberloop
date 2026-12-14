using Cadeira.Data.Interfaces;

namespace Cadeira.Data.Repository;

public sealed class ShopUnitOfWork(ShopDb db) : IShopUnitOfWork
{
    public Task SaveChangesAsync(CancellationToken ct) => db.SaveChangesAsync(ct);

    public Task InTransactionAsync(Guid shopId, Func<Task> work, CancellationToken ct) =>
        InTransactionAsync(shopId, async () =>
        {
            await work();
            return true;
        }, ct);

    public async Task<T> InTransactionAsync<T>(Guid shopId, Func<Task<T>> work, CancellationToken ct)
    {
        await using var transaction = await db.LockShop(shopId, ct);
        var result = await work();
        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
        return result;
    }
}
