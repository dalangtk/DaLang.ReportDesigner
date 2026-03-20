using DaLang.Report.Entity;
using DaLang.Report.Entity.Dtos;
using DaLang.Report.IService;
using DaLang.Report.Utils;

namespace DaLang.Report.Service;

public class AuthService : IAuthService
{

    public AuthService()
    {

    }
    public async Task<BaseResult<LoginOutput>> LoginAsync(LoginInput input)
    {
        var url = $"{GlobalConsts.BaseUrl}/api/admin/auth/login";
        var ret = await HttpUtil.Post<BaseResult<LoginOutput>>(url, input.ToJson());
        return ret;
    }
}
