namespace OTP.Repositories;

public interface IMaterialRepository : ICrudRepository<Material>
{
    bool NameExists(string name, int excludeId);
}
