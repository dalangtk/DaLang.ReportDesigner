namespace DaLang.Report.Utils;

public static class GlobalConsts
{
    static GlobalConsts()
    {
        BaseUrl = AppSettings.Configuration["WebApi:Uri"];
    }

    public static string Token { get; set; } = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJ1aWQiOjE2MTIyMzQxMTk4NjUwMSwidW4iOiJhZG1pbiIsIm5hIjoi566h55CG5ZGYIiwidXQiOjEwMCwiaWF0IjoxNzY4MzYxNjYxLCJ0aSI6MTYxMjIzNDEyMTM4MDUzLCJ0dCI6MSwiZGsiOiJtYXN0ZXJkYiIsInJlIjoiMTc2ODUzNDQ2MSIsIm5iZiI6MTc2ODM2MTY2MSwiZXhwIjoxNzY4NDQ4MDYxLCJpc3MiOiJkYWxhbmcubGltcyIsImF1ZCI6ImRhbGFuZy5saW1zIn0.Fi19m8NQGySXm0-CmuGffL97mr5D0eQHfHX_9nyGhD8";
    public static string BaseUrl = "http://localhost:8000";
}
