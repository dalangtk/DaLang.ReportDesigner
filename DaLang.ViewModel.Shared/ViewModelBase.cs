using CommunityToolkit.Mvvm.ComponentModel;
using DaLang.Report.Entity.Dtos;
using DaLang.Report.Entity.Enums;
using DaLang.Report.IService;
using DaLang.Report.Utils;
using NLog;
using Stimulsoft.Report;
using Stimulsoft.Report.Export;
using System.Collections.Concurrent;
using System.Collections.ObjectModel;
using System.IO;
using System.Net.Http;
using DaLang.Report.Entity.Entities;
using Yitter.IdGenerator;
using System.Web;
using SixLabors.ImageSharp;
using OnceMi.AspNetCore.OSS;

#if IsWpf
using System.Windows;
using System.Windows.Threading;
#endif

#if IsAvalonia
using Avalonia.Threading;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using static Stimulsoft.Report.Func;
#endif

namespace DaLang.ViewModel.Shared;

public partial class ViewModelBase : ObservableObject
{
    private static ViewModelBase _instance;
    public static ViewModelBase Instance
    {
        get
        {
            if (_instance == null)
                _instance = new ViewModelBase();
            return _instance;
        }
    }
    private ViewModelBase()
    {
    }

#if IsWpf
    protected Dispatcher BaseDispatcher = Application.Current.Dispatcher;
#endif

#if IsAvalonia
    protected Dispatcher BaseDispatcher = Dispatcher.UIThread;
#endif

    public IOSSService OssService;
    public OSSOptions OssOptions;
    public bool EnableOss = false;
    public long TenantId;
    public HttpClient HttpClient;
    public IExamReportService Service;
    public ILogger? Logger;

    [ObservableProperty]
    public ObservableCollection<ExamReportSource> _exams = new ObservableCollection<ExamReportSource>();
    public List<ReportTemplateDto> AllTemplates = new List<ReportTemplateDto>();
    public ConcurrentQueue<ReportChangeEvent> ReportChangeEvents = new ConcurrentQueue<ReportChangeEvent>();
    public static SpinLock sLock = new();
    public string BucketName = "dlims";
    public bool IsRunning = false;

    public void StartTask()
    {
        Task.Run(async () =>
        {
            while (true)
            {
                try
                {
                    await Task.Delay(1000);

                    if (IsRunning)
                        return;

                    IsRunning = true;
                    while (ReportChangeEvents.Any())
                    {
                        if (ReportChangeEvents.TryDequeue(out ReportChangeEvent e))
                            TemplateChange(e);
                    }

                    await BaseDispatcher.InvokeAsync(() =>
                    {
                        Exams.Clear();
                    });

                    //754566750498885
                    var reportTaskList = await Service.GetReportTask(TenantId);
                    await BaseDispatcher.InvokeAsync(() =>
                    {
                        foreach (var item in reportTaskList)
                            Exams.Add(item.ReportSource);
                    });

                    var taskGroup = reportTaskList.GroupBy(v => v.ExamInfoId);
                    var reportActions = new List<Task>();
                    ConcurrentBag<long> deleteFileExamIds = new();
                    ConcurrentBag<ExamSampleTrack> examSampleTracks = new();
                    ConcurrentBag<ReportFiles> reportFiles = new();
                    ConcurrentBag<long> successTaskIds = new();

                    reportActions = taskGroup.Select(x => Task.Run(async () =>
                    {
                        try
                        {
                            List<long> currTaskIds = x.Select(v => v.Id).ToList();
                            deleteFileExamIds.Add(x.First().ExamInfoId!.Value);
                            bool needCreateReport = false;

                            if (x.Count() == 1 && x.First().TaskType == (int)ReportTaskTypeEnum.Cancel)
                            {
                                needCreateReport = false;
                            }
                            else if (x.Count() == 1 && x.First().TaskType == (int)ReportTaskTypeEnum.Normal)
                            {
                                needCreateReport = true;
                            }
                            else
                            {
                                var currInfoTasks = x.ToList().OrderBy(v => v.ProTime).ToList();
                                if (currInfoTasks.Last().TaskType == (int)ReportTaskTypeEnum.Normal)
                                {
                                    needCreateReport = true;
                                }
                                else if (currInfoTasks.Last().TaskType == (int)ReportTaskTypeEnum.Cancel)
                                {
                                    needCreateReport = false;
                                }
                            }

                            if (needCreateReport)
                            {
                                if (!string.IsNullOrWhiteSpace(x.First().ReportSource.ReportExtend.ReportLogo))
                                {
                                    var logoBytes = await GetImageBytes(x.First().ReportSource.ReportExtend.ReportLogo);
                                    x.First().ReportSource.ReportExtend.ReportLogoBytes = logoBytes;
                                }
                                if (!string.IsNullOrWhiteSpace(x.First().ReportSource.ReportExtend.ReportSignature))
                                {
                                    var signatureBytes = await GetImageBytes(x.First().ReportSource.ReportExtend.ReportSignature);
                                    x.First().ReportSource.ReportExtend.ReportSignatureBytes = signatureBytes;
                                }
                                x.First().ReportSource.RoutineResults = ExamResultHelper.ChangeRoutineTable(x.First().ReportSource.ResultList);
                                var template = await GetTemplate(x.First());
                                var reportContent = await GetTemplateContent(template);

                                var reportDataSource = x.First().ReportSource;
                                var fileName = await CreateSingleReport(template, reportContent, reportDataSource);

                                reportFiles.Add(new ReportFiles
                                {
                                    Id = YitIdHelper.NextId(),
                                    TenantId = TenantId,
                                    ExamInfoId = x.First().ExamInfoId!.Value,
                                    FilePath = fileName,
                                    FileName = x.First().Barcode,
                                    ProId = x.First().ProId,
                                    ProName = x.First().ProName,
                                    ProTime = DateTime.Now
                                });

                                var track = AddTrack(x.First().ReportSource, "create report", OperationTypeEnum.CreateReport);
                                examSampleTracks.Add(track);
                            }
                            else
                            {
                                var track = AddTrack(x.First().ReportSource, "remove report", OperationTypeEnum.DeleteReport);
                                examSampleTracks.Add(track);
                            }

                            foreach (var item in currTaskIds)
                            {
                                successTaskIds.Add(item);
                            }

                            await BaseDispatcher.InvokeAsync(() =>
                            {
                                foreach (var item in x)
                                {
                                    item.ProcessStatus = 1;
                                    item.ReportSource.ProcessStatusName = "Processed";
                                }
                            });
                        }
                        catch (Exception ex)
                        {
                            Logger?.Error(ex, $"ExamInfoId:{x.First().ExamInfoId},Barcode:{x.First().ReportSource.Barcode},create report error!");
                            throw;
                        }
                    })).ToList();

                    await Task.WhenAll(reportActions);

                    var ids = deleteFileExamIds.Select(v => v).ToList();
                    var tracks = examSampleTracks.Select(v => v).ToList();
                    var files = reportFiles.Select(v => v).ToList();
                    var successIds = successTaskIds.Select(v => v).ToList();

                    await Service.SaveReports(ids, tracks, files, successIds);
                    //break;
                }
                catch (Exception ex)
                {
                    Logger?.Error(ex, "StartTask error!");
                }
                finally
                {
                    IsRunning = false;
                }
            }
        });
    }
    private ExamSampleTrack AddTrack(ExamReportSource source, string content, OperationTypeEnum type)
    {
        var sampleTrack = new ExamSampleTrack
        {
            Id = YitIdHelper.NextId(),
            TenantId = TenantId,
            Barcode = source.Barcode,
            GroupCode = source.GroupCode,
            GroupName = source.GroupName,
            TestDate = source.TestDate,
            SampleNo = source.SampleNo,
            TrackContent = content,
            OperationType = type,
            ProId = 0,
            ProName = "System",
            ProTime = DateTime.Now
        };
        return sampleTrack;
    }
    public async Task<byte[]> GetImageBytes(string url)
    {
        Uri uri = new Uri(url);
        var filename = HttpUtility.UrlDecode(uri.Segments.Last());
        var dirName = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Cache", "ImageCache");
        if (!Directory.Exists(dirName))
            Directory.CreateDirectory(dirName);
        var file = Path.Combine(dirName, filename);
        if (File.Exists(file))
        {
            return await File.ReadAllBytesAsync(file);
        }
        else
        {
            var fi = new FileInfo(file);
            var bytes = await HttpUtil.DownLoadImage(HttpClient, url);

            using (MemoryStream ms = new MemoryStream(bytes))
            {
                Image im = Image.Load(ms);
                im.Save(file);
            }
            return bytes;
        }
    }
    public async Task<string> CreateSingleReport(ReportTemplateDto template, string mainTemplateContent, ExamReportSource reportSource, bool isPreview = false, MemoryStream ms = null)
    {
        var stiReport = new StiReport();
        stiReport.LoadFromString(mainTemplateContent);
        stiReport.RegBusinessObject("ReportSource", reportSource);
        stiReport.GetSubReport += (s, e) =>
        {
            StiReport subSti = new StiReport();
            var subTemplate = AllTemplates?.FirstOrDefault(v => v.TemplateCode == e.SubReportName && v.IsValid);
            if (subTemplate == null)
            {
                Logger?.Error($"{reportSource.Id}-{reportSource.Barcode},template:{template.TemplateCode},sub report {e.SubReportName} not found!");
                throw new Exception($"sub report {e.SubReportName} not found!");
            }
            //don't use await and loadfromjson,otherwise sub report will become blank
            var subReportContent = GetTemplateContent(subTemplate).Result;
            subSti.LoadFromString(subReportContent);
            subSti.RegBusinessObject("ReportSource", reportSource);
            e.Report = subSti;
            subSti.Dispose();
        };

        if (isPreview)
        {
            stiReport.Pages[0].Watermark.Angle = 45;
            stiReport.Pages[0].Watermark.Font = new System.Drawing.Font("宋体", 200);
            stiReport.Pages[0].Watermark.Text = "preview";
        }

        stiReport.Dictionary.Synchronize();
        stiReport.Dictionary.SynchronizeBusinessObjects(2);

        var reportDir = Path.Combine("Reports", reportSource.TestDate.Value.Year.ToString(), reportSource.TestDate.Value.Month.ToString(), reportSource.TestDate.Value.Day.ToString(), reportSource.GroupName, reportSource.SampleNo);
        var reportDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, reportDir);
        if (!Directory.Exists(reportDirectory))
            Directory.CreateDirectory(reportDirectory);
        var reportPath = Path.Combine(reportDirectory, $"{reportSource.Barcode}.pdf");

        stiReport.Render();
        var settings = new StiPdfExportSettings();
        settings.ImageResolutionMode = StiImageResolutionMode.Exactly;
        settings.ImageCompressionMethod = StiPdfImageCompressionMethod.Jpeg;
        settings.Compressed = true;

        if (isPreview)
        {
            stiReport.ExportDocument(StiExportFormat.Pdf, ms);
            return $"{reportSource.Barcode}.pdf";
        }
        else
        {
            if (EnableOss)
            {
                var reportFileName = Path.Combine(reportDir, $"{reportSource.Barcode}.pdf").Replace(@"\", "/");
                ms = new MemoryStream();
                stiReport.ExportDocument(StiExportFormat.Pdf, ms);
                ms.Seek(0, SeekOrigin.Begin);
                await OssService.PutObjectAsync(BucketName, reportFileName, ms);

                var url = $"{OssOptions.Endpoint}/{BucketName}";
                var urlProtocol = OssOptions.IsEnableHttps ? "https" : "http";
                reportPath = $"{urlProtocol}://{url}/{reportDir}/{reportSource.Barcode}.pdf";
            }
            else
            {
                stiReport.ExportDocument(StiExportFormat.Pdf, reportPath);
            }
        }

        stiReport.Dispose();
        return reportPath;
    }
    public async Task<ReportTemplateDto> GetTemplate(CreateReportDto info)
    {
        if (!AllTemplates.Any())
            AllTemplates = await Service.GetAllTemplates(null);

        var mainTemplates = AllTemplates.FindAll(v => !v.IsSubTemplate);

        if (mainTemplates.Exists(v => v.PurCodes.AnyExists(info.ReportSource.PurCodes) && v.HospitalCode.AnyExists(info.ReportSource.CustomerCode)))
        {
            //hospital+purcode
            return mainTemplates.First(v => v.PurCodes.AnyExists(info.ReportSource.PurCodes) && v.HospitalCode.AnyExists(info.ReportSource.CustomerCode));
        }
        else if (mainTemplates.Exists(v => v.PurCodes.AnyExists(info.ReportSource.PurCodes) && v.GroupCode.AnyExists(info.ReportSource.GroupCode)))
        {
            //groupcode+purcode
            return mainTemplates.First(v => v.PurCodes.AnyExists(info.ReportSource.PurCodes) && v.GroupCode.AnyExists(info.ReportSource.GroupCode));
        }
        else if (mainTemplates.Exists(v => v.PurCodes.AnyExists(info.ReportSource.PurCodes)))
        {
            //purcode
            return mainTemplates.First(v => v.PurCodes.AnyExists(info.ReportSource.PurCodes));
        }
        else if (mainTemplates.Exists(v => v.HospitalCode.AnyExists(info.ReportSource.CustomerCode) && v.GroupCode.AnyExists(info.ReportSource.GroupCode)))
        {
            //hospital+groupcode
            return mainTemplates.First(v => v.HospitalCode.AnyExists(info.ReportSource.CustomerCode) && v.GroupCode.AnyExists(info.ReportSource.GroupCode));
        }
        else if (mainTemplates.Exists(v => v.GroupCode.AnyExists(info.ReportSource.GroupCode)))
        {
            //groupcode
            return mainTemplates.First(v => v.GroupCode.AnyExists(info.ReportSource.GroupCode));
        }
        else if (mainTemplates.Exists(v => v.HospitalCode.AnyExists(info.ReportSource.CustomerCode)))
        {
            //hospital
            return mainTemplates.First(v => v.HospitalCode.AnyExists(info.ReportSource.CustomerCode));
        }
        else
        {
            return info.ReportSource.ReportExtend.PaperType == 0 ? mainTemplates.First(v => v.TemplateCode == "General_A5") : mainTemplates.First(v => v.TemplateCode == "General_A4");
        }
    }
    public async Task<string> GetTemplateContent(ReportTemplateDto template)
    {
        string templateContent = string.Empty;
        var dirName = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Cache", "TemplateCache");
        var fileName = Path.Combine(dirName, $"{template.TemplateCode}.mrt");
        if (File.Exists(fileName))
        {
            using (StreamReader reader = new StreamReader(File.Open(fileName, FileMode.Open, FileAccess.Read, FileShare.Read)))
            {
                templateContent = await reader.ReadToEndAsync();
            }
        }
        else
        {
            var newTemplate = await Service.GetAllTemplates(template.Id);
            if (newTemplate.Any())
            {
                templateContent = newTemplate.First().TemplateContent;
                if (!Directory.Exists(dirName))
                    Directory.CreateDirectory(dirName);

                using (StreamWriter writer = new StreamWriter(fileName))
                {
                    await writer.WriteAsync(templateContent);
                }
            }
        }

        return templateContent;
    }
    protected async void TemplateChange(ReportChangeEvent e)
    {
        var fileName = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Cache", "TemplateCache", $"{e.TemplateCode}.mrt");

        if (File.Exists(fileName))
            File.Delete(fileName);

        var flag = false;
        sLock.Enter(ref flag);

        AllTemplates.RemoveAll(v => v.Id == e.Id);
        var newTemplate = await Service.GetAllTemplates(e.Id);
        if (newTemplate.Any())
            AllTemplates.Add(newTemplate.First());

        sLock.Exit();
    }
}
