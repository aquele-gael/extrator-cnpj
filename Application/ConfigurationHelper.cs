using Microsoft.Extensions.Configuration;

namespace Application
{
    public static class ConfigurationHelper
    {
        public static IConfiguration BuildConfigFile()
        {
            return new ConfigurationBuilder()
                .SetBasePath(Environment.CurrentDirectory)
                .AddJsonFile("appsettings.Production.json", optional: true)
                .AddJsonFile("appsettings.json")
                .Build();
        }
    }
}