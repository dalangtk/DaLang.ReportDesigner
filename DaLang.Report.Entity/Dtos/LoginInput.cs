using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace DaLang.Report.Entity.Dtos;

public class LoginInput
{
    /// <summary>
    /// 账号
    /// </summary>
    [Required(ErrorMessage = "用户名不能为空")]
    [NotNull]
    public string UserName { get; set; } = "Admin";

    /// <summary>
    /// 密码
    /// </summary>
    [Required(ErrorMessage = "密码不能为空")]
    [NotNull]
    public string Password { get; set; } = "1";

    /// <summary>
    /// 密码键
    /// </summary>
    public string PasswordKey { get; set; }

    /// <summary>
    /// 验证码Id
    /// </summary>
    public string CaptchaId { get; set; }

    /// <summary>
    /// 验证码数据
    /// </summary>
    public string CaptchaData { get; set; }
}
public class LoginOutput
{
    public string Token { get; set; }
}
