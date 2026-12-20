using Autofac;
using PdfSharp;
using Serilog;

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
            var loggerFactory = LoggingConfigurator.Configure();
            PdfSharpLicense.SetAgplLicense();

            Application.ThreadException += (_, e) =>
            {
                Log.Error(e.Exception, "Необработанная ошибка");
                MessageBox.Show(e.Exception.GetBaseException().Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            };

            try
            {
                Log.Information("Приложение запущено");
                using var container = ContainerConfigurator.Build(loggerFactory);
                Application.Run(container.Resolve<MainForm>());
            }
            finally
            {
                Log.Information("Приложение закрыто");
                Log.CloseAndFlush();
            }
        }
    }
}