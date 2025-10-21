using Microsoft.Extensions.Configuration;

namespace ConfigurationDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
           var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .AddEnvironmentVariables()
                .AddCommandLine(args)   
                .Build();

            //var dbConnectionString = configuration.GetSection("DbConnectionString"). Get<string>();
            var dbConnectionString = configuration.GetValue<string>("DbConnectionString");

            Console.WriteLine(dbConnectionString);

            var publicConfiguration = configuration.GetValue<string>("PUBLIC");
            Console.WriteLine(publicConfiguration);
        }
    }
}
