using APIDESAFIOCAIXA.Data;
using APIDESAFIOCAIXA.Repositorio;
using APIDESAFIOCAIXA.Repositorio.interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace APIDESAFIOCAIXA
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddEntityFrameworkSqlite()
                .AddDbContext<ProdutosBancariosDBContex>(
                    Options => Options.UseSqlite(builder.Configuration.GetConnectionString("DataBase"))
                );

            builder.Services.AddScoped<IProdutosBancariosRepositorio, ProdutosBancariosRepositorio>();
            
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();

        }
    }
}







