using SqlSugar;

namespace DaLang.Report.Entity.Entities;


[SugarTable(TableName = "report_task")]
public class ReportTask : ITenantIdFilter, IDeletedFilter
{
    public virtual long? TenantId { get; set; }
    public virtual bool IsDeleted { get; set; } = false;
    public long Id { get; set; }
    /// <summary>
    ///检验信息Id
    ///</summary>
    public long? ExamInfoId { get; set; }
    /// <summary>
    /// 条码
    /// </summary>
    public string Barcode { get; set; }
    /// <summary>
    ///任务类型0创建 1手工上传 2取消 3合并
    ///</summary>
    public int? TaskType { get; set; }
    /// <summary>
    ///任务优先级
    ///</summary>
    public int? TaskPriority { get; set; }
    /// <summary>
    ///处理状态
    ///</summary>
    public int ProcessStatus { get; set; } = 0;
    /// <summary>
    ///合并检验信息Id
    ///</summary>
    public string? ExamInfoIds { get; set; }
    /// <summary>
    ///合并信息
    ///</summary>
    public string? MergeInfo { get; set; }
    /// <summary>
    /// 创建人Id
    /// </summary>
    public long ProId { get; set; }
    /// <summary>
    /// 创建人
    /// </summary>
    public string ProName { get; set; }
    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime ProTime { get; set; }
}
