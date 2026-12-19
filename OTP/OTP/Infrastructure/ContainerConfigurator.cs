using Autofac;
using Microsoft.Extensions.Logging;

namespace OTP.Infrastructure;

public static class ContainerConfigurator
{
    public static IContainer Build(ILoggerFactory loggerFactory)
    {
        var builder = new ContainerBuilder();

        builder.RegisterInstance(loggerFactory).As<ILoggerFactory>().ExternallyOwned();
        builder.RegisterGeneric(typeof(Logger<>)).As(typeof(ILogger<>)).SingleInstance();
        builder.RegisterType<DataContext>().InstancePerDependency();

        builder.RegisterType<MaterialRepository>().As<IMaterialRepository>().InstancePerDependency();
        builder.RegisterType<ProductRepository>().As<IProductRepository>().InstancePerDependency();
        builder.RegisterType<WarehouseRepository>().As<IWarehouseRepository>().InstancePerDependency();
        builder.RegisterType<StockMovementRepository>().As<IStockMovementRepository>().InstancePerDependency();
        builder.RegisterType<PurchaseRequestRepository>().As<IPurchaseRequestRepository>().InstancePerDependency();

        builder.RegisterType<DirectoryWordReport>().InstancePerDependency();
        builder.RegisterType<OperationsExcelReport>().InstancePerDependency();
        builder.RegisterType<StockPiePdfReport>().InstancePerDependency();

        builder.RegisterType<MainForm>();
        builder.RegisterType<MaterialListForm>().ExternallyOwned();
        builder.RegisterType<ProductListForm>().ExternallyOwned();
        builder.RegisterType<WarehouseListForm>().ExternallyOwned();
        builder.RegisterType<StockMovementListForm>().ExternallyOwned();
        builder.RegisterType<PurchaseRequestListForm>().ExternallyOwned();
        builder.RegisterType<DirectoryReportForm>().ExternallyOwned();
        builder.RegisterType<OperationsReportForm>().ExternallyOwned();
        builder.RegisterType<StockPieReportForm>().ExternallyOwned();

        return builder.Build();
    }
}
