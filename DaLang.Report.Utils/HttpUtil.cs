using Newtonsoft.Json;
using System.Net;
using System.Text;

namespace DaLang.Report.Utils;

public class HttpUtil
{
    public static async Task<T> Get<T>(string url, Dictionary<string, object> param, bool addToken = false)
    {
        string p = string.Empty;
        if (param != null && param.Count() > 0)
        {
            foreach (var keypair in param)
            {
                if (keypair.Value != null)
                {
                    p += $"{keypair.Key}={keypair.Value}&";
                }
            }
        }
        if (!string.IsNullOrEmpty(p))
        {
            p = p.TrimEnd('&');
        }
        var httpClient = new HttpClient();
        if (addToken)
            httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {GlobalConsts.Token}");
        var response = await httpClient.GetAsync($"{url}?{p}", HttpCompletionOption.ResponseContentRead);
        string strJson = await response.Content.ReadAsStringAsync();
        return strJson.ToObj<T>();
    }
    public static async Task<T> Post<T>(string url, string postData, bool addToken = false) where T : class
    {
        var httpContent = new StringContent(postData, Encoding.UTF8, "application/json");
        var httpClient = new HttpClient();
        if (addToken)
            httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {GlobalConsts.Token}");

        var response = await httpClient.PostAsync($"{url}", httpContent);

        var respContent = await response.Content.ReadAsStringAsync();
        var ret = respContent.ToObj<T>();
        return ret;
    }
    public static async Task<T> Put<T>(string url, string postData, bool addToken = false) where T : class
    {
        var httpContent = new StringContent(postData, Encoding.UTF8, "application/json");
        var httpClient = new HttpClient();
        if (addToken)
            httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {GlobalConsts.Token}");

        var response = await httpClient.PutAsync($"{url}", httpContent);

        var respContent = await response.Content.ReadAsStringAsync();
        var ret = respContent.ToObj<T>();
        return ret;
    }
    public static async Task<T> Delete<T>(string url, string postData, bool addToken = false) where T : class
    {
        var httpContent = new StringContent(postData, Encoding.UTF8, "application/json");
        var httpClient = new HttpClient();
        if (addToken)
            httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {GlobalConsts.Token}");

        var response = await httpClient.DeleteAsync($"{url}?id={postData}");

        var respContent = await response.Content.ReadAsStringAsync();
        var ret = respContent.ToObj<T>();
        return ret;
    }

    public static async Task<byte[]> DownLoadImage(HttpClient client, string url)
    {
        var response = await client.GetAsync(url);
        response.EnsureSuccessStatusCode();
        var imageBytes = await response.Content.ReadAsByteArrayAsync();
        return imageBytes;
    }
}
