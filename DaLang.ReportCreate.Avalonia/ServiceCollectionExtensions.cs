using DaLang.Report.IService;
using DaLang.Report.Service;
using DaLang.Report.Utils;
using DaLang.ReportCreate.Avalonia.ViewModels;
using DaLang.ViewModel.Shared.Config;
using Microsoft.Extensions.DependencyInjection;
using NLog;

namespace DaLang.ReportCreate.Avalonia;

public static class ServiceCollectionExtensions
{
    public static void AddCommonServices(this IServiceCollection collection)
    {
        collection.Configure<OSSOptions>(AppSettings.Configuration.GetSection("OssConfig"));
        collection.AddHttpClient();
        collection.AddSingleton<ILogger>(LogManager.GetCurrentClassLogger());
        collection.AddTransient<IExamReportService, ExamReportService>();
        collection.AddSingleton<MainWindowViewModel>();
    }
}
