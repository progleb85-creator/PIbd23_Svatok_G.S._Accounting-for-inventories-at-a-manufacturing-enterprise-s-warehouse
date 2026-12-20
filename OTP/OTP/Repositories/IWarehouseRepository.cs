namespace OTP.Repositories;

public interface IWarehouseRepository : ICrudRepository<Warehouse>
{
    bool NameExists(string name, int excludeId);
}
