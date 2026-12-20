using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace OTP.Repositories.Implementations;

public abstract class EfOperationRepository<T> : IOperationRepository<T> where T : Entity
{
    protected EfOperationRepository(DataContext context, ILogger logger)
    {
        Context = context;
        Logger = logger;
    }

    protected DataContext Context { get; }

    protected ILogger Logger { get; }

    protected virtual bool UsesTransaction => false;

    protected virtual IQueryable<T> Query => Context.Set<T>().AsNoTracking();

    public IReadOnlyList<T> GetAll()
    {
        var items = Query.OrderBy(item => item.Id).ToList();
        Logger.LogInformation("{Entity}: получено записей {Count}", typeof(T).Name, items.Count);
        return items;
    }

    public virtual void Add(T item)
    {
        Guard.NotNull(item, nameof(item));
        Logger.LogInformation("{Entity}: добавление {@Item}", typeof(T).Name, item);

        Execute("добавление", () =>
        {
            Context.Set<T>().Add(item);
            Context.SaveChanges();
        });

        Logger.LogInformation("{Entity}: добавлено, Id = {Id}", typeof(T).Name, item.Id);
    }

    protected void Execute(string action, Action work)
    {
        try
        {
            if (UsesTransaction)
            {
                using var transaction = Context.Database.BeginTransaction();
                work();
                transaction.Commit();
            }
            else
            {
                work();
            }
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "{Entity}: ошибка операции «{Action}»", typeof(T).Name, action);
            throw;
        }
        finally
        {
            Context.ChangeTracker.Clear();
        }
    }
}
