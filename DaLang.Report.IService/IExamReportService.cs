using DaLang.Report.Entity.Dtos;
using DaLang.Report.Entity.Entities;

namespace DaLang.Report.IService;

public interface IExamReportService
{
    Task<List<CreateReportDto>> GetReportTask(long tenantId, long? examInfoId = null, bool isPreview = false);
    Task<List<ReportTemplateDto>> GetAllTemplates(long? reportId);
    Task<string> GetReportContent(long reportId);

    Task<bool> SaveReports(List<long> deleteFileExamIds,List<ExamSampleTrack> sampleTracks,List<ReportFiles> reportFiles,List<long> successTaskIds);
}
