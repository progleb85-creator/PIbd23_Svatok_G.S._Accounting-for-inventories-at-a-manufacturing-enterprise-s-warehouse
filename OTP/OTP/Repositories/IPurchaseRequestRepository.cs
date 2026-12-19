namespace OTP.Repositories;

public interface IPurchaseRequestRepository : IOperationRepository<PurchaseRequest>
{
    bool HasOpenRequest(int materialId);

    void CloseOpenRequests(int materialId);
}
