using JobSearch.Configuration;
using Microsoft.Extensions.Configuration;

namespace JobSearch
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            IConfiguration configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .Build();

            var appSettings = new AppSettings();
            configuration.Bind(appSettings);

            ApplicationConfiguration.Initialize();
            Application.Run(new Form1(appSettings));
        }
    }
}