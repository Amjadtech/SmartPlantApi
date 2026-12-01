using Microsoft.EntityFrameworkCore;
using SmartPlantApi.Services;
using SmartPlantApi.Data;
using SmartPlantApi.Repositories;


namespace SmartPlantApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();



            // Registrerer databasen til US10 med Entity Framework.
            builder.Services.AddDbContext<SmartPlantDbContext>(options =>
                options.UseMySQL(
                    builder.Configuration.GetConnectionString("SmartPlantDatabase")
                    ?? throw new InvalidOperationException(
                        "Databaseforbindelsen mangler.")));


            // Registrerer repository til US10.
            // Scoped betyder, at der oprettes en instans pr. HTTP-request.
            builder.Services.AddScoped<IPlantRepository, PlantRepository>();



            // Registrerer vores plantesøgningsservice
            builder.Services.AddHttpClient<PlantSearchService>();

            // Registrerer vores service til plantens plejebehov
            builder.Services.AddHttpClient<OpenPlantbookService>();

            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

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
