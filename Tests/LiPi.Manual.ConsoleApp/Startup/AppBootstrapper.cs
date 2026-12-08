using LiPi.FuncHelper.ServiceRegistry;
using LiPi.Manual.ConsoleApp.TestRunners;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;

namespace LiPi.Manual.ConsoleApp.Startup
{
    public static class AppBootstrapper
    {
        #region Public Methods

        public static IServiceProvider Build()
        {
            SetEnvironmentVariables();

            var services = new ServiceCollection();
            var config = CreateConfiguration();

            services.AddLiPiServices(config);
            services.AddLogging();

            RegisterTestRunners(services);

            return services.BuildServiceProvider();
        }

        public static IReadOnlyDictionary<string, string> LoadSecrets()
        {
            var secretsFile = Path.Combine(AppContext.BaseDirectory, "secrets.local.json");

            if (!File.Exists(secretsFile))
            {
                return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            }

            var json = File.ReadAllText(secretsFile);
            var secrets = JsonConvert.DeserializeObject<Dictionary<string, string>>(json);

            return new Dictionary<string, string>(
                secrets ?? new Dictionary<string, string>(),
                StringComparer.OrdinalIgnoreCase);
        }

        #endregion Public Methods

        #region Private Methods

        private static IConfiguration CreateConfiguration()
        {
            var envName = Environment.GetEnvironmentVariable("LIPI_APP_ENV");
            var appsettingsFile = !string.IsNullOrWhiteSpace(envName)
                ? $"appsettings.{envName}.json"
                : "appsettings.json";

            appsettingsFile = Path.Combine(AppContext.BaseDirectory, appsettingsFile);

            var configuration = new ConfigurationBuilder()
                .AddJsonFile(appsettingsFile, optional: true, reloadOnChange: true)
                .AddEnvironmentVariables()
                .Build();

            return configuration;
        }

        private static void SetEnvironmentVariables()
        {
            var secrets = LoadSecrets();

            foreach (var secret in secrets)
            {
                Environment.SetEnvironmentVariable(secret.Key, secret.Value);
            }
        }

        private static void RegisterTestRunners(IServiceCollection services)
        {
            services.AddTransient<SampleTestRunner>();
        }

        #endregion Private Methods
    }
}
