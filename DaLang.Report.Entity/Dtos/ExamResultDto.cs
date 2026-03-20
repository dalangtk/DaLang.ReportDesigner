using DaLang.Report.Entity.Entities;

namespace DaLang.Report.Entity.Dtos;

public class ExamResultDto : ExamResult
{
    public string DisplayReference => string.IsNullOrWhiteSpace(DisplayRange) ? ItemReference : DisplayRange;
}
