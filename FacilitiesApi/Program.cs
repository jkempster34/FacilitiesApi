using FacilitiesApi.Data;
using FacilitiesApi.Repositories;
using Microsoft.EntityFrameworkCore;

namespace FacilitiesApi;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.

        builder.Services.AddControllers();
        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();

        builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite("Data Source=facilities.db"));
        
        builder.Services.AddScoped<ILenderRepository, LenderRepository>();

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            using var scope = app.Services.CreateScope();
            // A scope it’s a temporary container that gives you a fresh DbContext just for that operation,
            // then disposes it when you’re done. Runs at Startup
            // This is not the only way, or even the best way to seed data, its just one way!
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            DataSeeder.Seed(db);
            
            app.MapOpenApi();
            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("/openapi/v1.json", "Facilities API");
            });

        }

        app.UseHttpsRedirection();

        app.UseAuthorization();


        app.MapControllers();

        app.Run();
    }
}