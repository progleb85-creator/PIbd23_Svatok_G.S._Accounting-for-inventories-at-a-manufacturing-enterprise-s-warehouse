using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OTP.Models.Enums;

namespace OTP.Repositories.Implementations;

public sealed class StockMovementRepository : EfOperationRepository<StockMovement>, IStockMovementRepository
{
    public StockMovementRepository(DataContext context, ILogger<StockMovementRepository> logger)
        : base(context, logger)
    {
    }

    protected override bool UsesTransaction => true;

    protected override IQueryable<StockMovement> Query => base.Query.Include(movement => movement.Items);

    public decimal GetBalance(int materialId, int? warehouseId = null)
        => SumQuantity(MovementType.Receipt, materialId, warehouseId)
           - SumQuantity(MovementType.IssueToProduction, materialId, warehouseId);

    public decimal GetDefectPercent(int materialId)
    {
        var issued = SumQuantity(MovementType.IssueToProduction, materialId, null);

        return issued == 0
            ? 0
            : SumQuantity(MovementType.DefectReturn, materialId, null) / issued * 100;
    }

    private decimal SumQuantity(MovementType type, int materialId, int? warehouseId)
        => Context.MovementItems
            .Where(item => item.MaterialId == materialId
                           && item.Movement!.Type == type
                           && (warehouseId == null || item.Movement.WarehouseId == warehouseId))
            .Sum(item => (decimal?)item.Quantity) ?? 0;
}
