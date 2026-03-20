using DaLang.Report.IService;
using DaLang.Report.Service;
using DaLang.ReportCreate.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using NLog;
using System.IO;
using System.Net.Http;
using System.Windows;
using Yitter.IdGenerator;
using static Stimulsoft.Report.StiOptions;

namespace DaLang.ReportCreate;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    public App()
    {
        Services = ConfigureServices();

        var logger = Services.GetRequiredService<ILogger>();
        var dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Cache");
        if (Directory.Exists(dir))
        {
            try
            {
                Directory.Delete(dir, true);
            }
            catch (Exception ex)
            {
                logger.Error(ex, ex.Message);
                throw;
            }
        }


    }

    /// <summary>
    /// Gets the current <see cref="App"/> instance in use
    /// </summary>
    public new static App Current => (App)Application.Current;

    /// <summary>
    /// Gets the <see cref="IServiceProvider"/> instance to resolve application services.
    /// </summary>
    public IServiceProvider Services { get; }

    /// <summary>
    /// Configures the services for the application.
    /// </summary>
    private static IServiceProvider ConfigureServices()
    {
        var options = new IdGeneratorOptions(9);
        YitIdHelper.SetIdGenerator(options);

        var services = new ServiceCollection();
        services.AddSingleton<ILogger>(LogManager.GetCurrentClassLogger());
        services.AddTransient<IExamReportService, ExamReportService>();
        services.AddTransient<MainWindowViewModel>();
        return services.BuildServiceProvider();
    }
}
