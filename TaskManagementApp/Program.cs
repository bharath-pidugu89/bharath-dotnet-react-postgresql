using Microsoft.EntityFrameworkCore;
using TaskManagementApp.Data;


namespace TaskManagementApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();

            builder.Services.AddOpenApi();

            // Add Entity Framework
            builder.Services.AddDbContext<TaskManagementDbContext>(options =>
                options.UseNpgsql(builder.Configuration.GetConnectionString("TaskManagementDb")));

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.UseSwaggerUI(options =>
                {
                    options.SwaggerEndpoint("/openapi/v1.json", "My API v1");
                }); // Serves interactive UI at /swagger
            }

            app.UseHttpsRedirection();
            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
