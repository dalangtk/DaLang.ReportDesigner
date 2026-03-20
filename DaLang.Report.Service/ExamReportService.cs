using DaLang.Report.Entity.Dtos;
using DaLang.Report.Entity.Entities;
using DaLang.Report.Entity.Enums;
using DaLang.Report.IService;
using Dm.util;
using static DaLang.Report.Utils.SqlSugarHelper;

namespace DaLang.Report.Service;

public class ExamReportService : IExamReportService
{
    public async Task<List<ReportTemplateDto>> GetAllTemplates(long? reportId)
    {
        var templates = await Db.Queryable<ReportTemplate>()
            .WhereIF(reportId != null, v => v.Id == reportId)
            .Where(v => v.IsValid && v.TemplateType == 1)
            .IgnoreColumns(v => v.TemplateContent)
            .Select(v => new ReportTemplateDto
            {
                Id = v.Id,
                TemplateCode = v.TemplateCode,
                TemplateName = v.TemplateName,
                GroupCode = v.GroupCode,
                HospitalCode = v.HospitalCode,
                ItemCodes = v.ItemCodes,
                PurCodes = v.PurCodes,
                SampleNoSymbols = v.SampleNoSymbols,
                GenderCode = v.GenderCode,
                BeginTime = v.BeginTime,
                EndTime = v.EndTime,
                IsSubTemplate = v.IsSubTemplate,
                TemplateType = v.TemplateType,
                TemplateContent = reportId == null ? null : v.TemplateContent
            })
            .ToListAsync();
        return templates;
    }

    public async Task<string> GetReportContent(long reportId)
    {
        var template = await Db.Queryable<ReportTemplate>()
            .Select(v => new ReportTemplateDto
            {
                TemplateContent = v.TemplateContent,
            })
            .FirstAsync();
        return template.TemplateContent;
    }

    public async Task<List<CreateReportDto>> GetReportTask(long tenantId, long? examInfoId = null, bool isPreview = false)
    {
        List<CreateReportDto> ret = new();

        if (!isPreview)
        {
            ret = await Db.Queryable<ReportTask>()
                .Where(v => v.ProcessStatus == 0 && v.TenantId == tenantId)
                .WhereIF(examInfoId != null, v => v.ExamInfoId == examInfoId)
                .OrderBy(v => v.ProTime)
                .Take(10)
                .Select<CreateReportDto>()
                .ToListAsync();
        }
        List<long> examInfoIds = new List<long>();
        if (!isPreview)
        {
            if (!ret.Any())
                return ret;
            examInfoIds = ret.FindAll(v => v.TaskType == 0 || v.TaskType == 3).Select(v => v.ExamInfoId!.Value).ToList();
            if (!examInfoIds.Any())
                return ret;
        }
        else
        {
            examInfoIds.Add(examInfoId.Value);
        }

        var exams = await Db.Queryable<ExamInfo>()
            .Where(v => examInfoIds.Contains(v.Id))
            .Select<ExamReportSource>()
            .ToListAsync();
        if (!exams.Any())
            return ret;

        if (isPreview)
        {
            ret = new List<CreateReportDto>
            {
                 new CreateReportDto
                 {
                      Barcode = exams.First().Barcode,
                      ExamInfoId = exams.First().Id,
                      ReportSource = exams.First(),
                      TaskType = 0
                 }
            };
        }

        var examResultList = await Db.Queryable<ExamResult>()
            .Where(v => examInfoIds.Contains(v.ExamInfoId))
            .Select<ExamResultDto>()
            .ToListAsync();

        var customerCodes = exams.Select(v => v.CustomerCode).Distinct();
        List<ReportExtendDto> allReportExtends = new();
        if (customerCodes.Any())
        {
            allReportExtends = await Db.Queryable<TenantReportExtend>()
                .LeftJoin<CustomerReportExtend>((a, b) => a.TenantId == b.TenantId && customerCodes.Contains(b.CustomerCode))
                .Where((a, b) => a.TenantId == tenantId)
            .Select((a, b) => new ReportExtendDto
            {
                CustomerCode = b.CustomerCode,
                TenantLogo = a.ReportLogo,
                TenantSignature = a.ReportSignature,
                CustomerLogo = b.CustomerLogo,
                CustomerSignature = b.CustomerSignature,
                TenantMainTitle = a.ReportMainTitle,
                TenantSubTitle = a.ReportSubTitle,
                CustomerMainTitle = b.ReportMainTitle,
                CustomerSubTitle = b.ReportSubTitle,
                TenantAddress = a.Address,
                CustomerAddress = b.Address,
                TenantTelephone = a.Telephone,
                CustomerTelephone = b.Telephone,
                IsGenerateReport = b.IsGenerateReport,
                ReportPriority = b.ReportPriority,
                ImageDpi = b.ImageDpi,
                LanguageType = b.LanguageType,
                GenerateTitleType = b.GenerateTitleType,
                CanSearchReportChannel = b.CanSearchReportChannel,
                PaperType = b.PaperType,
            }).ToListAsync();
        }

        foreach (var curr in ret)
        {
            var currExam = exams.FirstOrDefault(v => v.Id == curr.ExamInfoId);
            if (currExam == null)
                continue;

            curr.ReportSource = currExam;

            var currExtend = allReportExtends.FirstOrDefault(v => v.CustomerCode == currExam.CustomerCode);
            if (currExtend == null)
                currExtend = allReportExtends.FirstOrDefault(v => string.IsNullOrWhiteSpace(v.CustomerCode));

            curr.ReportSource.ReportExtend = currExtend!;
            curr.ReportSource.ResultList = examResultList.FindAll(v => v.ExamInfoId == currExam.Id);
        }
        return ret;
    }

    public async Task<bool> SaveReports(List<long> deleteFileExamIds, List<ExamSampleTrack> sampleTracks, List<ReportFiles> reportFiles, List<long> successTaskIds)
    {
        await Db.BeginTranAsync();

        try
        {
            var examIndoIds = reportFiles.Select(v => v.ExamInfoId).Distinct().ToList();

            var examInfos = await Db.Queryable<ExamInfo>()
                .Where(v => examIndoIds.Contains(v.Id))
                .ToListAsync();

            await Db.Updateable<ExamInfo>()
                .SetColumns(v => new ExamInfo
                {
                    SampleStatus = (int)SampleStatusEnum.Reported,
                    SampleStatusName = "已报告"
                })
                .Where(v => examIndoIds.Contains(v.Id) && v.SampleStatus == (int)SampleStatusEnum.SecondCheck)
                .ExecuteCommandAsync();

            var taskIds = examInfos.Select(v => v.TaskId).Distinct().ToList();

            var tasks = await Db.Queryable<ExamTask>()
                .Where(v => taskIds.Contains(v.Id))
                .ToListAsync();

            await Db.Updateable<ApplyPurpose>().SetColumns(v => new ApplyPurpose
            {
                SampleStatus = (int)SampleStatusEnum.Reported,
                SampleStatusName = "已报告"
            })
                .Where(v => taskIds.Contains(v.TaskId) && v.SampleStatus == (int)SampleStatusEnum.SecondCheck)
                .ExecuteCommandAsync();

            await Db.Updateable<ReportFiles>()
                .SetColumns(v => new ReportFiles
                {
                    IsValid = false,
                    ModId = 0,
                    ModName = "System",
                    ModTime = DateTime.Now,
                    IsModified = true
                })
                .Where(v => deleteFileExamIds.Contains(v.ExamInfoId) && v.IsValid)
                .ExecuteCommandAsync();

            await Db.Updateable<ReportTask>()
                .SetColumns(v => new ReportTask
                {
                    ProcessStatus = 1
                })
                .Where(v => successTaskIds.Contains(v.Id) && v.ProcessStatus == 0)
                .ExecuteCommandAsync();

            await Db.Insertable(sampleTracks).ExecuteCommandAsync();

            await Db.Insertable(reportFiles).ExecuteCommandAsync();

            await Db.CommitTranAsync();
            return true;
        }
        catch (Exception)
        {
            await Db.RollbackTranAsync();
            throw;
        }
    }
}
