using DaLang.Report.Entity;
using DaLang.Report.Entity.Dtos;
using DaLang.Report.Entity.Entities;
using DaLang.Report.IService;
using DaLang.Report.Utils;

namespace DaLang.Report.Service
{
    public class ReportTempService : IReportTempService
    {

        public async Task<BaseResult<List<ReportTemplate>>> GetAllTemplateList(ReportTemplateQueryInput input)
        {
            var url = $"{GlobalConsts.BaseUrl}/api/template/report-template/get-all-template-list";
            var ret = await HttpUtil.Post<BaseResult<List<ReportTemplate>>>(url, input.ToJson(), true);
            return ret;
        }

        public async Task<BaseResult<ExamReportSource>> GetExamReportSource(long examInfoId)
        {
            var param = new Dictionary<string, object>()
            {
                {"ExamInfoId" , examInfoId }
            };
            var url = $"{GlobalConsts.BaseUrl}/api/template/report-template/get-exam-report-source";
            var ret = await HttpUtil.Get<BaseResult<ExamReportSource>>(url, param, true);
            return ret;
        }
        public async Task<BaseResult<long>> AddTemplate(ReportTemplate input)
        {
            var url = $"{GlobalConsts.BaseUrl}/api/template/report-template/add";
            var ret = await HttpUtil.Post<BaseResult<long>>(url, input.ToJson(), true);
            return ret;
        }

        public async Task<BaseResult> UpdateTemplate(ReportTemplate input)
        {
            var url = $"{GlobalConsts.BaseUrl}/api/template/report-template/update";
            var ret = await HttpUtil.Put<BaseResult>(url, input.ToJson(), true);
            return ret;
        }

        public async Task<BaseResult> UpdateContent(ReportTemplate input)
        {
            var url = $"{GlobalConsts.BaseUrl}/api/template/report-template/update-content";
            var ret = await HttpUtil.Put<BaseResult>(url, input.ToJson(), true);
            return ret;
        }

        public async Task<BaseResult> DeleteTemplate(long id)
        {
            var url = $"{GlobalConsts.BaseUrl}/api/template/report-template/delete";
            var ret = await HttpUtil.Delete<BaseResult>(url, id.ToString(), true);
            return ret;
        }

        public async Task<BaseResult> CopyTemplate(long id)
        {
            var param = new Dictionary<string, object>()
            {
                {"id" , id }
            };
            var url = $"{GlobalConsts.BaseUrl}/api/template/report-template/copy-template";
            var ret = await HttpUtil.Get<BaseResult>(url, param, true);
            return ret;
        }
    }
}
