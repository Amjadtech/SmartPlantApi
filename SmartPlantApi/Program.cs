namespace SmartPlantApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Register services
            builder.Services.AddControllers();
            builder.Services.AddOpenApi();

            // Configure CORS
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("SmartPlantFrontend", policy =>
                {
                    policy.WithOrigins(
                            "http://127.0.0.1:5500",
                            "http://localhost:5500")
                          .AllowAnyHeader()
                          .AllowAnyMethod();
                });
            });

            var app = builder.Build();

            // Configure development environment
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            // Configure HTTP request pipeline
            app.UseHttpsRedirection();

            app.UseCors("SmartPlantFrontend");

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}