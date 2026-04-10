
using AiResumeScreening.Api.Infrastructure;
using AiResumeScreeningApi.Repositories;
using AiResumeScreeningApi.Repositories.Interfaces;
using AiResumeScreeningApi.Services;
using AiResumeScreeningApi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using Microsoft.Extensions.DependencyInjection;

namespace AiResumeScreeningApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // EF Core
            builder.Services.AddDbContext<AppDbContext>(opts =>
                opts.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            // Repositories & Services
            builder.Services.AddScoped<IJobRepository, JobRepository>();
            // builder.Services.AddScoped<IResumeRepository, ResumeRepository>(); // add later
            builder.Services.AddScoped<IJobService, JobService>();
            builder.Services.AddScoped<IAiMatchingService, AiMatchingService>();
            builder.Services.AddScoped<IAdminRepository, AdminRepository>();
            builder.Services.AddScoped<IAdminService, AdminService>();

            // Automapper
            builder.Services.AddAutoMapper(
                cfg => { },
                typeof(MappingProfiles)
            );


            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();           

            builder.Services.AddEndpointsApiExplorer();

            // CORS for Angular dev server
            builder.Services.AddCors(opts =>
            {
                opts.AddPolicy("allowAngular", p =>
                    p.WithOrigins("http://localhost:4200").AllowAnyHeader().AllowAnyMethod());
            });


            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }
            // Enable HSTS only if NOT in development
            if (!app.Environment.IsDevelopment())
            {
                app.UseHsts();
            }
            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.UseCors("allowAngular");
            app.UseSwaggerUI(options =>
            {
                // Point UI to the built-in OpenAPI endpoint
                options.SwaggerEndpoint("/openapi/v1.json", "OrderManagement API v1");
                // options.RoutePrefix = string.Empty;
            });
            app.MapControllers();

            app.Run();
        }
    }
}
