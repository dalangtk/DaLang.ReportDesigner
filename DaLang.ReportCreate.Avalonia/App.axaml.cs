using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Core.Plugins;
using Avalonia.Markup.Xaml;
using DaLang.ReportCreate.Avalonia.ViewModels;
using DaLang.ReportCreate.Avalonia.Views;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using NLog;
using OnceMi.AspNetCore.OSS;
using System;
using System.IO;
using Yitter.IdGenerator;

namespace DaLang.ReportCreate.Avalonia
{
    public partial class App : Application
    {
        public override void Initialize()
        {
            AvaloniaXamlLoader.Load(this);
        }

        private WebApplication? _webApp;
        public override void OnFrameworkInitializationCompleted()
        {
            var options = new IdGeneratorOptions(9);
            YitIdHelper.SetIdGenerator(options);

            var collection = new ServiceCollection();
            collection.AddCommonServices();

            var services = collection.BuildServiceProvider();
            var ossOption = services.GetService<IOptions<OSSOptions>>()?.Value;
            collection.AddSingleton(ossOption!);
            collection.AddOSSService(ossOption.Provider.ToString(), option =>
            {
                option.Provider = ossOption.Provider;
                option.Endpoint = ossOption.Endpoint;
                option.Region = ossOption.Region;
                option.AccessKey = ossOption.AccessKey;
                option.SecretKey = ossOption.SecretKey;
                option.IsEnableHttps = ossOption.IsEnableHttps;
                option.IsEnableCache = ossOption.IsEnableCache;
            });
            services = collection.BuildServiceProvider();

            var logger = services.GetRequiredService<ILogger>();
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

            var vm = services.GetRequiredService<MainWindowViewModel>();
            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                // Line below is needed to remove Avalonia data validation.
                // Without this line you will get duplicate validations from both Avalonia and CT
                BindingPlugins.DataValidators.RemoveAt(0);
                desktop.MainWindow = new MainWindow
                {
                    DataContext = vm
                };
            }

            var builder = WebApplication.CreateBuilder();
            builder.WebHost.UseUrls("http://localhost:5001");

            builder.Services.AddControllers();

            var app = builder.Build();
            app.MapControllers();

            _webApp = app;
            _ = app.StartAsync();

            base.OnFrameworkInitializationCompleted();
        }
    }
}