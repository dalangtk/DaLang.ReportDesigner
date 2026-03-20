using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Input;
using Avalonia.Input.Platform;
using CommunityToolkit.Mvvm.Input;
using DaLang.Report.Entity.Dtos;
using DaLang.Report.IService;
using DaLang.Report.Utils;
using DaLang.ViewModel.Shared;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.Extensions.Options;
using NLog;
using OnceMi.AspNetCore.OSS;
using Stimulsoft.Base;
using System.Collections.ObjectModel;
using System.Net.Http;

namespace DaLang.ReportCreate.Avalonia.ViewModels;

public partial class MainWindowViewModel
{
    public ViewModelBase ViewModelBase { get; } = ViewModelBase.Instance;
    public MainWindowViewModel(IExamReportService examReportSourceService, ILogger logger, IHttpClientFactory httpClientFactory, IOSSServiceFactory ossFactory, OSSOptions options)
    {
        ViewModelBase.Instance.Service = examReportSourceService;
        ViewModelBase.Instance.Logger = logger;
        ViewModelBase.Instance.HttpClient = httpClientFactory.CreateClient();
        //_service = examReportSourceService;
        //_logger = logger;
        //_httpClient = httpClientFactory.CreateClient();

        var license = AppSettings.Configuration["StiLicense"];
        if (!string.IsNullOrWhiteSpace(license))
            StiLicense.LoadFromString(license);

        ViewModelBase.Instance.OssOptions = options;
        ViewModelBase.Instance.OssService = ossFactory.Create(ViewModelBase.Instance.OssOptions.Provider.ToString());

        ViewModelBase.Instance.EnableOss = bool.Parse(AppSettings.Configuration["EnableOss"]!);
        ViewModelBase.Instance.TenantId = long.Parse(AppSettings.Configuration["TenantId"]!);
        //_tenantId = long.Parse(AppSettings.Configuration["TenantId"]!);

        ViewModelBase.Instance.Exams = new ObservableCollection<ExamReportSource>();
        ViewModelBase.Instance.StartTask();
    }

    public RelayCommand<ExamReportSource> Copy { get; } = new RelayCommand<ExamReportSource>(async (row) =>
    {
        if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            IClipboard clipboard = TopLevel.GetTopLevel(desktop.MainWindow!)!.Clipboard!;
            var dataObject = new DataObject();
            dataObject.Set(DataFormats.Text, row?.Barcode);
            await clipboard.SetDataObjectAsync(dataObject);
        }
    });
}
