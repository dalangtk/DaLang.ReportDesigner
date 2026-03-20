using DaLang.Report.Entity.Entities;

namespace DaLang.Report.Entity.Dtos;

public class CreateReportDto : ReportTask
{
    public ExamReportSource ReportSource { get; set; }
}
