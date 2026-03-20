using DaLang.Report.Entity;
using DaLang.Report.Entity.Dtos;

namespace DaLang.Report.IService;

public interface IAuthService
{
    Task<BaseResult<LoginOutput>> LoginAsync(LoginInput input);
}
