using Microsoft.Extensions.Logging;
using OTP.Repositories.Implementations;

namespace OTP.Repositories.Implementations;

public sealed class WarehouseRepository : EfCrudRepository<Warehouse>, IWarehouseRepository
{
    public WarehouseRepository(DataContext context, ILogger<WarehouseRepository> logger)
        : base(context, logger)
    {
    }

    public bool NameExists(string name, int excludeId)
    {
        var normalized = name.Trim().ToLower();
        return Context.Warehouses.Any(w => w.Id != excludeId && w.Name.ToLower() == normalized);
    }
}
