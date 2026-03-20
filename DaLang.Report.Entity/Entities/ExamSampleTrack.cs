using DaLang.Report.Entity.Enums;
using SqlSugar;

namespace DaLang.Report.Entity.Entities;

[SugarTable("exam_sample_track")]
public class ExamSampleTrack
{
    /// <summary>
    ///Id
    ///</summary>
    public long Id { get; set; }
    /// <summary>
    ///租户Id
    ///</summary>
    public long TenantId { get; set; }
    /// <summary>
    ///条码
    ///</summary>
    public string Barcode { get; set; }
    /// <summary>
    ///组别代码
    ///</summary>
    public string GroupCode { get; set; }
    /// <summary>
    ///组别名称
    ///</summary>
    public string GroupName { get; set; }
    /// <summary>
    /// 检测日期
    /// </summary>
    public DateTime? TestDate { get; set; }
    /// <summary>
    ///流水号
    ///</summary>
    public string? SampleNo { get; set; }
    /// <summary>
    ///记录内容
    ///</summary>
    public string? TrackContent { get; set; }
    /// <summary>
    ///操作类型
    ///</summary>
    public OperationTypeEnum OperationType { get; set; }
    /// <summary>
    /// 创建者Id
    /// </summary>
    public long? ProId { get; set; }
    /// <summary>
    /// 创建者姓名
    /// </summary>
    public string? ProName { get; set; }
    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime ProTime { get; set; }
}
