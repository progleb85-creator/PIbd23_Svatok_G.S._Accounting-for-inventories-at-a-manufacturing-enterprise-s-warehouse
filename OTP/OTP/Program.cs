using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Serilog;
using Serilog.Extensions.Logging;
using Unity;
using Unity.Lifetime;
using Unity.Microsoft.Logging;
using OTP.Data;
using OTP.Repositories;
using OTP.Repositories.Implementations;
using OTP.Forms;

namespace OTP
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(CreateContainer().Resolve<FormMain>());
        }

        private static IUnityContainer CreateContainer()
        {
            var container = new UnityContainer();
            var loggerFactory = CreateLoggerFactory();

            container.AddExtension(new LoggingExtension(loggerFactory));
            container.RegisterInstance<ILoggerFactory>(loggerFactory);

            container.RegisterType<DataContext>(new TransientLifetimeManager());

            container.RegisterType<IMaterialRepository, MaterialRepository>(new TransientLifetimeManager());
            container.RegisterType<IProductRepository, ProductRepository>(new TransientLifetimeManager());
            container.RegisterType<IWarehouseRepository, WarehouseRepository>(new TransientLifetimeManager());
            container.RegisterType<IProductionIssueRepository, ProductionIssueRepository>(new TransientLifetimeManager());
            container.RegisterType<IDefectReturnRepository, DefectReturnRepository>(new TransientLifetimeManager());
            container.RegisterType<IPurchaseRequestRepository, PurchaseRequestRepository>(new TransientLifetimeManager());

            return container;
        }

        private static ILoggerFactory CreateLoggerFactory()
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json")
                .Build();

            var logger = new LoggerConfiguration()
                .ReadFrom.Configuration(configuration)
                .CreateLogger();

            return new SerilogLoggerFactory(logger);
        }
    }
}