
using Microsoft.Extensions.DependencyInjection;

namespace WebDemo
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Configuration.AddInMemoryCollection(new[] {
                new KeyValuePair<string, string?>("abc", "cdf")
            });

            //foreach (var source in builder.Configuration.Sources)
            //    {
            //    Console.WriteLine(source.GetType().FullName);
            //}

            //var demoData = builder.Configuration.GetSection("abc").Get<string>();

            //var conf = builder.Configuration.GetRequiredSection("WebDemoConfig").Get<WebDemoConfig>();
            //if (conf == null)
            //{
            //    throw new Exception("conf is run");
            //}
            //builder.Services.AddSingleton<WebDemoConfig>(conf);

            builder.Services.Configure<WebDemoConfig>(builder.Configuration.GetRequiredSection("WebDemoConfig")); // conf bizim açýdan okunup bu confda çalýþtýðýný görmek mümkün bu satýrla



            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
