using Microsoft.Extensions.Configuration;

namespace LiPi.Config.Configs.Appsettings;

public sealed class AppSettings : IAppSettings
{
    private readonly IConfiguration _config;

    public AppSettings(IConfiguration config)
    {
        _config = config;

        AppEnvironment = _config[AppConstants.AppEnvironment] ?? AppConstants.DevelopmentEnvironment;
        ApiKey = _config[AppConstants.ApiKey] ?? string.Empty;
        FinnhubApiKey = _config[AppConstants.FinnhubApiKey] ?? string.Empty;
    }

    public string AppEnvironment { get; set; }
    public string ApiKey { get; set; }
    public string FinnhubApiKey { get; set; }
}