using Microsoft.Extensions.Logging;
using OTP.Repositories.Implementations;

namespace OTP.Repositories.Implementations;

public sealed class MaterialRepository : EfCrudRepository<Material>, IMaterialRepository
{
    public MaterialRepository(DataContext context, ILogger<MaterialRepository> logger)
        : base(context, logger)
    {
    }

    public bool NameExists(string name, int excludeId)
    {
        var normalized = name.Trim().ToLower();
        return Context.Materials.Any(m => m.Id != excludeId && m.Name.ToLower() == normalized);
    }
}
