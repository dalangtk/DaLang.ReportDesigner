using System.Data;

namespace DaLang.Report.Entity.Dtos;

public class ExamReportSource : ExamInfoDto
{
    private string _processStatusName;
    public string ProcessStatusName
    {
        get => _processStatusName;
        set => SetProperty(ref _processStatusName, value);
    }
    public List<ExamResultDto> ResultList { get; set; }
    public ReportExtendDto ReportExtend { get; set; }
    public DataTable RoutineResults { get; set; }
}
