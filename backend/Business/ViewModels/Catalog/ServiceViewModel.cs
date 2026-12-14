using Cadeira.Domain;

namespace Cadeira.Business.ViewModels.Catalog;

public sealed record ServiceViewModel(
    Guid Id,
    Guid ShopId,
    string Name,
    int Minutes,
    decimal Price,
    int BufferMinutes,
    bool Public)
{
    internal static ServiceViewModel From(Service service) => new(
        service.Id, service.ShopId, service.Name, service.Minutes, service.Price, service.BufferMinutes, service.Public);
}
