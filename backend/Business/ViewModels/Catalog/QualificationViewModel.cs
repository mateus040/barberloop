using Cadeira.Domain;

namespace Cadeira.Business.ViewModels.Catalog;

public sealed record QualificationViewModel(Guid Id, Guid ShopId, Guid BarberId, Guid ServiceId)
{
    internal static QualificationViewModel From(Qualification qualification) =>
        new(qualification.Id, qualification.ShopId, qualification.BarberId, qualification.ServiceId);
}
