using OTP.Entities;

namespace OTP.Repositories;

public interface IStockMovementRepository : IOperationRepository<StockMovement>
{
    decimal GetBalance(int materialId, int? warehouseId = null);

    decimal GetDefectPercent(int materialId);
}
