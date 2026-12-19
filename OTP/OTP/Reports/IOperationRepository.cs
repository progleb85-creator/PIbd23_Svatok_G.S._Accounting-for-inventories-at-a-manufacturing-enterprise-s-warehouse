using OTP.Repositories;

namespace OTP.Reports;

public interface IOperationRepository<T> where T : Entity
{
    IReadOnlyList<T> GetAll();

    void Add(T item);
}
