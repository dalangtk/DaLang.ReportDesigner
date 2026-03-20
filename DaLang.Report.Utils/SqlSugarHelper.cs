using DaLang.Report.Entity;
using SqlSugar;
using System.Diagnostics;

namespace DaLang.Report.Utils;

public class SqlSugarHelper
{
    public static SqlSugarScope Db = new SqlSugarScope(new ConnectionConfig()
    {
        ConnectionString = AppSettings.Configuration["Connstr"],//连接符字串
        DbType = (DbType)int.Parse(AppSettings.Configuration["DbType"]),//数据库类型
        IsAutoCloseConnection = true //不设成true要手动close
    },
    db =>
    {
        db.Aop.OnLogExecuting = (sql, pars) =>
        {
            Debug.WriteLine(UtilMethods.GetNativeSql(sql, pars));
        };
        db.Aop.OnError = ex =>
        {
            if (ex.Parametres == null) return;
            var log = $"【{DateTime.Now}——错误SQL】\r\n {ex.Message} \r\n{UtilMethods.GetNativeSql(ex.Sql, (SugarParameter[])ex.Parametres)}\r\n";
            var originColor = Console.ForegroundColor;
            Debug.WriteLine(log);
        };
        var tenantId = long.Parse(AppSettings.Configuration["TenantId"]);
        db.QueryFilter.AddTableFilter<ITenantIdFilter>(u => u.TenantId == tenantId);
        db.QueryFilter.AddTableFilter<IDeletedFilter>(u => u.IsDeleted == false);
    });
}
