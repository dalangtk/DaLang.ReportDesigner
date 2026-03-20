using DaLang.Report.Entity;
using DaLang.Report.Entity.Dtos;
using DaLang.Report.Entity.Entities;

namespace DaLang.Report.IService;

public interface IReportTempService
{
    Task<BaseResult<List<ReportTemplate>>> GetAllTemplateList(ReportTemplateQueryInput input);

    Task<BaseResult<ExamReportSource>> GetExamReportSource(long examInfoId);

    Task<BaseResult<long>> AddTemplate(ReportTemplate input);
    Task<BaseResult> UpdateTemplate(ReportTemplate input);
    Task<BaseResult> UpdateContent(ReportTemplate input);
    Task<BaseResult> DeleteTemplate(long id);
    Task<BaseResult> CopyTemplate(long id);
}
