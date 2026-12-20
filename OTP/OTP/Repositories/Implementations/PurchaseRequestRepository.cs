using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OTP.Models.Enums;
using OTP.Repositories.Implementations;

namespace OTP.Repositories.Implementations;

public sealed class PurchaseRequestRepository : EfOperationRepository<PurchaseRequest>, IPurchaseRequestRepository
{
    public PurchaseRequestRepository(DataContext context, ILogger<PurchaseRequestRepository> logger)
        : base(context, logger)
    {
    }

    public bool HasOpenRequest(int materialId)
        => Context.PurchaseRequests.Any(r => r.MaterialId == materialId && r.Status == RequestStatus.Open);

    public void CloseOpenRequests(int materialId)
    {
        Logger.LogInformation("PurchaseRequest: закрытие открытых заявок по материалу {MaterialId}", materialId);

        var closed = Context.PurchaseRequests
            .Where(r => r.MaterialId == materialId && r.Status == RequestStatus.Open)
            .ExecuteUpdate(setters => setters.SetProperty(r => r.Status, RequestStatus.Fulfilled));

        Logger.LogInformation("PurchaseRequest: закрыто заявок {Count}", closed);
    }
}
