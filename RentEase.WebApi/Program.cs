
using RentEase.Application.Mapping;
using Microsoft.EntityFrameworkCore;
using RentEase.WebApi.Data;

using RentEase.Application.Interfaces;
using RentEase.Application.Services;
using RentEase.Domain.Interfaces;
using RentEase.Infrastructure.Repositories;
using RentEase.Infrastructure;



namespace RentEase.WebApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

           
            //// Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            //// Add DbContext with SQL Server
            builder.Services.AddDbContext<AppDbContext>(options =>
          options.UseSqlServer(
              builder.Configuration.GetConnectionString("DefaultConnection")
          ));



            // Add AutoMapper
            builder.Services.AddAutoMapper(
     cfg => { },
     typeof(MappingProfile)
 );

            builder.Services.AddScoped<IRentalService, RentalService>();
            builder.Services.AddScoped<IRentalRepository, RentalRepository>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();
            app.UseCors(p => p.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
            app.UseAuthorization();
            app.UseAuthentication();
            app.MapControllers();
            app.Run();
        }

      
    }
}
