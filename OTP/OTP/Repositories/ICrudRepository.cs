using OTP.Entities;

namespace OTP.Repositories;

public interface ICrudRepository<T> : IOperationRepository<T> where T : Entity
{
    T? GetById(int id);

    void Update(T item);

    void Delete(int id);
}
