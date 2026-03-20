namespace DaLang.Report.Entity.Enums;

/// <summary>
/// 报告任务类别枚举
/// </summary>
public enum ReportTaskTypeEnum
{
    /// <summary>
    /// 常规
    /// </summary>
    Normal = 0,
    /// <summary>
    /// 手工上传
    /// </summary>
    ManualUpload = 1,
    /// <summary>
    /// 取消
    /// </summary>
    Cancel = 2,
    /// <summary>
    /// 合并
    /// </summary>
    Merge = 3
}
