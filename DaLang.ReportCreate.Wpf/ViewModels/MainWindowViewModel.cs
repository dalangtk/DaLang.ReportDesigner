using DaLang.Report.Entity.Dtos;
using DaLang.Report.IService;
using DaLang.Report.Utils;
using DaLang.ViewModel.Shared;
using NLog;
using Stimulsoft.Base;
using System.Collections.ObjectModel;

namespace DaLang.ReportCreate.ViewModels;

public partial class MainWindowViewModel
{
    public ViewModelBase ViewModelBase { get; } = ViewModelBase.Instance;
    public MainWindowViewModel(IExamReportService examReportSourceService, ILogger logger)
    {
        ViewModelBase.Instance.Service = examReportSourceService;
        ViewModelBase.Instance.Logger = logger;
        ViewModelBase.Instance.HttpClient = new System.Net.Http.HttpClient();
        //_service = examReportSourceService;
        //_logger = logger;
        //_httpClient = httpClientFactory.CreateClient();

        var license = AppSettings.Configuration["StiLicense"];
        if (!string.IsNullOrWhiteSpace(license))
            StiLicense.LoadFromString(license);

        ViewModelBase.Instance.TenantId = long.Parse(AppSettings.Configuration["TenantId"]!);
        //_tenantId = long.Parse(AppSettings.Configuration["TenantId"]!);

        ViewModelBase.Instance.Exams = new ObservableCollection<ExamReportSource>();
        ViewModelBase.Instance.StartTask();
    }
}
