using DaLang.Report.Entity.Dtos;
using DaLang.Report.Entity.Entities;
using DaLang.Report.IService;
using DaLang.Report.Utils;
using DaLang.ReportDesigner.Components;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using Stimulsoft.Base;
using Stimulsoft.Base.Localization;
using Stimulsoft.Report;
using System.IO;
using System.Net.Http;
using System.Windows;

namespace DaLang.ReportDesigner.Pages;

public partial class Main
{
    [Inject] public required IReportTempService _templateService { get; set; }
    private MainWindow _mainWindow { get; set; }
    private long? _examInfoId { get; set; } = 755968044658757;
    private bool _loading = false;
    private List<ReportTemplate>? Items { get; set; } = new List<ReportTemplate>();

    private StiReport? _report = null;

    public Main(MainWindow mw)
    {
        try
        {
            _mainWindow = mw;
            _mainWindow.Hide();
            _mainWindow.ResizeMode = System.Windows.ResizeMode.CanResize;
            _mainWindow.Width = 1000;
            _mainWindow.Height = 700;
            _mainWindow.Left = (SystemParameters.PrimaryScreenWidth / 2) - (_mainWindow.Width / 2);
            _mainWindow.Top = (SystemParameters.PrimaryScreenHeight / 2) - (_mainWindow.Height / 2);
            _mainWindow.WindowState = WindowState.Maximized;
            _mainWindow.Show();

            StiLicense.LoadFromString(AppSettings.Configuration["StiLicense"]);
            StiLocalization.DirectoryLocalization = $@"{AppDomain.CurrentDomain.BaseDirectory}\Resource\Localization\";
            StiLocalization.CultureName = "zh-CHS";
            StiOptions.Engine.GlobalEvents.SavingReportInDesigner += GlobalEvents_SavingReportInDesigner;
            StiOptions.Engine.GlobalEvents.ClosingDesigner += (_, _) => _report?.Dispose();
        }
        catch (Exception e)
        {
            OpenDialogAsync(e.Message);
        }
    }

    private async void GlobalEvents_SavingReportInDesigner(object sender, Stimulsoft.Report.Design.StiSavingObjectEventArgs e)
    {
        try
        {
            var content = _report.SaveToJsonString();
            var id = long.Parse(_report.Tag.ToString());
            var templateInput = new ReportTemplate
            {
                Id = id,
                TemplateContent = content,
            };

            var ret = await _templateService.UpdateContent(templateInput);
            if (ret.Success)
            {
                var currTemplate = Items!.First(v => v.Id == templateInput.Id);
                var mrtName = $"{currTemplate.TemplateCode}_{currTemplate.TemplateName}";
                var dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "RptFiles", mrtName);
                if (!Directory.Exists(dir))
                    Directory.CreateDirectory(dir);
                mrtName += DateTime.Now.ToString("yyyyMMddHHmmss");
                var fileName = Path.Combine(dir, $"{mrtName}.mrt");
                _report.Save(fileName);
                currTemplate.TemplateContent = content;
            }
            else
                await OpenDialogAsync(ret.Msg);
        }
        catch (Exception ex)
        {
            await OpenDialogAsync(ex.Message);
        }
    }
    private async Task DesignTemplate(ReportTemplate template)
    {
        try
        {
            if (_examInfoId == null || _examInfoId <= 0)
            {
                await OpenDialogAsync("please input exam id.");
                return;
            }
            var clent = new HttpClient();
            var ret = await _templateService.GetExamReportSource(_examInfoId!.Value);
            if (ret.Success)
            {
                var reportSource = ret.Data;
                reportSource.RoutineResults = ExamResultHelper.ChangeRoutineTable(reportSource.ResultList);
                if (!string.IsNullOrWhiteSpace(reportSource.ReportExtend.ReportLogo))
                {
                    var logoBytes = await HttpUtil.DownLoadImage(clent, reportSource.ReportExtend.ReportLogo);
                    reportSource.ReportExtend.ReportLogoBytes = logoBytes;
                }
                if (!string.IsNullOrWhiteSpace(reportSource.ReportExtend.ReportSignature))
                {
                    var signatureBytes = await HttpUtil.DownLoadImage(clent, reportSource.ReportExtend.ReportSignature);
                    reportSource.ReportExtend.ReportSignatureBytes = signatureBytes;
                }

                _report = new StiReport();

                if (!string.IsNullOrWhiteSpace(template.TemplateContent))
                    _report.LoadFromJson(template.TemplateContent);

                _report.Tag = template.Id;
                _report.RegBusinessObject("ReportSource", reportSource);
                _report.GetSubReport += (s, e) =>
                {
                    StiReport subSti = new StiReport();
                    var subTemplate = Items?.FirstOrDefault(v => v.TemplateCode == e.SubReportName && v.IsValid);
                    if (subTemplate == null)
                    {
                        throw new Exception($"子报表{e.SubReportName}未找到");
                    }
                    subSti.LoadFromJson(subTemplate.TemplateContent);
                    subSti.RegBusinessObject("ReportSource", reportSource);
                    e.Report = subSti;
                    subSti.Dispose();
                };

                _report.Dictionary.Synchronize();
                _report.Dictionary.SynchronizeBusinessObjects(2);
                _report.DesignWithWpf();
            }
            else
                await OpenDialogAsync(ret.Msg);
        }
        catch (Exception ex)
        {
            await OpenDialogAsync(ex.Message);
        }
    }

    private async Task EditTemplate(ReportTemplate template)
    {
        try
        {
            var options = new DialogOptions
            {
                MaxWidth = MaxWidth.Medium,
                FullWidth = true
            };
            var parameters = new DialogParameters<TemplateEditForm>
            {
                {x=>x.Template,template },
                { x => x.ShowCancel, true },
            };
            var d = await DialogService.ShowAsync<TemplateEditForm>("新增模板", parameters, options);

            var res = await d.Result;
            if (res == DialogResult.Ok(true))
                await RefreshTemplate();
        }
        catch (Exception ex)
        {
            await OpenDialogAsync(ex.Message);
        }
    }
    private async Task AddTemplate()
    {
        try
        {
            var options = new DialogOptions
            {
                MaxWidth = MaxWidth.Medium,
                FullWidth = true
            };
            var parameters = new DialogParameters<TemplateEditForm>
            {
                { x => x.ShowCancel, true },
            };
            var d = await DialogService.ShowAsync<TemplateEditForm>("新增模板", parameters, options);

            var res = await d.Result;
            if (res == DialogResult.Ok(true))
                await RefreshTemplate();
        }
        catch (Exception ex)
        {
            await OpenDialogAsync(ex.Message);
        }
    }
    private async Task DeleteTemplate(ReportTemplate template)
    {
        try
        {
            var ret = await OpenYesAndNoDialogAsync($"确定删除{template.TemplateName}?");
            var res = await ret.Result;
            if (!res.Canceled)
            {
                var r = await _templateService.DeleteTemplate(template.Id);
                if (r.Success)
                {
                    await OpenDialogAsync("删除成功");
                    await RefreshTemplate();
                }
                else
                    await OpenDialogAsync(r.Msg);
            }
        }
        catch (Exception ex)
        {
            await OpenDialogAsync(ex.Message);
        }
    }
    private async Task CopyTemplate(ReportTemplate template)
    {
        try
        {
            var ret = await OpenYesAndNoDialogAsync($"确定复制{template.TemplateName}?");
            var res = await ret.Result;
            if (!res.Canceled)
            {
                var r = await _templateService.CopyTemplate(template.Id);
                if (r.Success)
                {
                    await OpenDialogAsync("复制成功");
                    await RefreshTemplate();
                }
                else
                    await OpenDialogAsync(r.Msg);
            }
        }
        catch (Exception ex)
        {
            await OpenDialogAsync(ex.Message);
        }
    }

    protected override async void OnInitialized()
    {
        base.OnInitialized();

        await RefreshTemplate();
    }
    private async Task RefreshTemplate()
    {
        try
        {
            _loading = true;
            var ret = await _templateService.GetAllTemplateList(new ReportTemplateQueryInput());
            if (ret.Success)
                Items = ret.Data;
            else
                await OpenDialogAsync(ret.Msg);
        }
        catch (Exception ex)
        {
            await OpenDialogAsync(ex.Message);
        }
        finally
        {
            _loading = false;
            StateHasChanged();
        }
    }
    private async Task<IDialogReference> OpenYesAndNoDialogAsync(string msg)
    {
        var options = new DialogOptions
        {
            CloseOnEscapeKey = true
        };
        var parameters = new DialogParameters<MyDialog>
        {
            { x => x.ContentText, msg },
            { x => x.ShowCancel, true },
        };
        var d = await DialogService.ShowAsync<MyDialog>("消息", parameters, options);
        return d;
    }
    private Task OpenDialogAsync(string msg)
    {
        var options = new DialogOptions
        {
            CloseOnEscapeKey = true
        };
        var parameters = new DialogParameters<MyDialog>
        {
            { x => x.ContentText, msg },
        };
        return DialogService.ShowAsync<MyDialog>("消息", parameters, options);
    }
}
