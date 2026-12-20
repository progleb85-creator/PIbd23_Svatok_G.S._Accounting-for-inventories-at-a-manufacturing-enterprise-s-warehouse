using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace OTP.Repositories.Implementations;

public abstract class EfCrudRepository<T> : EfOperationRepository<T>, ICrudRepository<T> where T : Entity
{
    protected EfCrudRepository(DataContext context, ILogger logger)
        : base(context, logger)
    {
    }

    public T? GetById(int id)
    {
        var item = Query.FirstOrDefault(entity => entity.Id == id);
        Logger.LogInformation("{Entity}: поиск по Id = {Id}, найдено: {Found}", typeof(T).Name, id, item is not null);
        return item;
    }

    public virtual void Update(T item)
    {
        Guard.NotNull(item, nameof(item));
        Logger.LogInformation("{Entity}: обновление {@Item}", typeof(T).Name, item);

        Execute("обновление", () =>
        {
            Context.Set<T>().Update(item);
            Context.SaveChanges();
        });

        Logger.LogInformation("{Entity}: обновлено, Id = {Id}", typeof(T).Name, item.Id);
    }

    public void Delete(int id)
    {
        Logger.LogInformation("{Entity}: удаление, Id = {Id}", typeof(T).Name, id);
        var deleted = 0;

        Execute("удаление", () => deleted = Context.Set<T>().Where(entity => entity.Id == id).ExecuteDelete());

        Logger.LogInformation("{Entity}: удалено записей {Count}", typeof(T).Name, deleted);
    }
}
