namespace LiPi.Config.Configs.Appsettings;

public interface IAppSettings
{
    string AppEnvironment { get; set; }
    string ApiKey { get; set; }
    string FinnhubApiKey { get; set; }
}