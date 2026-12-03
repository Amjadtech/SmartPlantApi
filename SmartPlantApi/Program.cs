
using SmartPlantApi.Models;
using SmartPlantApi.Services;

namespace SmartPlantApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllers();

            // Registrerer vores plantesøgningsservice
            builder.Services.AddHttpClient<PlantSearchService>();

            builder.Services.AddOpenApi();

            builder.Services.AddSingleton<SensorConnection>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            // Gør det muligt at åbne index.html som hjemmesidens forside
            app.UseDefaultFiles();
            app.UseStaticFiles();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}