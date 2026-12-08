using LiPi.Manual.ConsoleApp.Startup;
using LiPi.Manual.ConsoleApp.TestRunners;
using Microsoft.Extensions.DependencyInjection;

namespace LiPi.Manual.ConsoleApp
{
    public class Program
    {
        #region Main

        public static async Task Main(string[] args)
        {
            var serviceProvider = AppBootstrapper.Build();

            await serviceProvider.GetRequiredService<SampleTestRunner>().TestUploadBlob();
        }

        #endregion Main
    }
}
