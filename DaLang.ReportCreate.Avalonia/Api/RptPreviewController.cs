using DaLang.Report.Utils;
using DaLang.ViewModel.Shared;
using Microsoft.AspNetCore.Mvc;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace DaLang.ReportCreate.Avalonia.Api
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class RptPreviewController
    {
        public RptPreviewController()
        {

        }

        public async Task<FileResult> Preview(long examIndoId)
        {
            var reportTaskList = await ViewModelBase.Instance.Service.GetReportTask(ViewModelBase.Instance.TenantId, 754566750498885, true);

            if (!string.IsNullOrWhiteSpace(reportTaskList.First().ReportSource.ReportExtend.ReportLogo))
            {
                var logoBytes = await ViewModelBase.Instance.GetImageBytes(reportTaskList.First().ReportSource.ReportExtend.ReportLogo);
                reportTaskList.First().ReportSource.ReportExtend.ReportLogoBytes = logoBytes;
            }
            if (!string.IsNullOrWhiteSpace(reportTaskList.First().ReportSource.ReportExtend.ReportSignature))
            {
                var signatureBytes = await ViewModelBase.Instance.GetImageBytes(reportTaskList.First().ReportSource.ReportExtend.ReportSignature);
                reportTaskList.First().ReportSource.ReportExtend.ReportSignatureBytes = signatureBytes;
            }

            reportTaskList.First().ReportSource.RoutineResults = ExamResultHelper.ChangeRoutineTable(reportTaskList.First().ReportSource.ResultList);
            var template = await ViewModelBase.Instance.GetTemplate(reportTaskList.First());
            var reportContent = await ViewModelBase.Instance.GetTemplateContent(template);

            var reportDataSource = reportTaskList.First().ReportSource;
            var ms = new MemoryStream();
            var fileName = await ViewModelBase.Instance.CreateSingleReport(template, reportContent, reportDataSource, true, ms);
            ms.Seek(0, SeekOrigin.Begin);
            var actionresult = new FileStreamResult(ms, "application/pdf");
            actionresult.FileDownloadName = fileName;
            return actionresult;
        }
    }
}
