namespace DaLang.Report.Entity;

public class BaseResult
{
    /// <summary>
    /// 是否成功标记
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// 编码
    /// </summary>
    public string Code { get; set; }

    /// <summary>
    /// 消息
    /// </summary>
    public string Msg { get; set; }
}
public class BaseResult<T> : BaseResult
{
    /// <summary>
    /// 数据
    /// </summary>
    public T Data { get; set; }
}