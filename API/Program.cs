using API.Middlewares;
using Application;
using Application.Services;
using Application.Services.Interfaces;
using Domain.Repository;
using NetTopologySuite.Geometries;
using Repository.PostgreSQL.Entity;
using WebServices;
using WebServices.Interfaces;
using Logging;
using Domain.Exceptions;

namespace API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddHealthChecks();

            builder.Services.AddSingleton<MapperConfigProvider>();
            builder.Services.AddScoped<Logging.ILogger, FileLogger>();
            // Repositories
            builder.Services.AddSingleton<ICnaeRepository, CnaeRepository>();
            builder.Services.AddScoped<IEmpresaRepository, EmpresaRepository>();
            builder.Services.AddScoped<IEstabelecimentoRepository, EstabelecimentoRepository>();
            builder.Services.AddScoped<IMotivoSituacaoCadastralRepository, MotivoSituacaoCadastralRepository>();
            builder.Services.AddScoped<INaturezaJuridicaRepository, NaturezaJuridicaRepository>();
            builder.Services.AddScoped<IQualificacaoDeSocioRepository, QualificacaoDeSocioRepository>();
            builder.Services.AddScoped<ISocioRepository, SocioRepository>();
            builder.Services.AddTransient<IApiKeyRepository, ApiKeyRepository>();
            // Services
            builder.Services.AddScoped<ICnaeService, CnaeService>();
            builder.Services.AddScoped<IEmpresaService, EmpresaService>();
            builder.Services.AddScoped<IEstabelecimentoService, EstabelecimentoService>();
            builder.Services.AddScoped<IMotivoSituacaoCadastralService, MotivoSituacaoCadastralService>();
            builder.Services.AddScoped<INaturezaJuridicaService, NaturezaJuridicaService>();
            builder.Services.AddScoped<IQualificacaoDeSocioService, QualificacaoDeSocioService>();
            builder.Services.AddScoped<ISocioService, SocioService>();
            builder.Services.AddTransient<IApiKeyService, ApiKeyService>();
            // Webservices
            builder.Services.AddTransient<IGeocodeWebservice, GeocodeWebservice>();

            builder.Services
                .AddGraphQLServer()
                .OnSchemaError((desc, exc) =>
                {
                    new FileLogger().Log(exc.Message + "\n" + exc.StackTrace, "Schema");
                    Console.WriteLine($"{exc.Message}\n{exc.StackTrace}");
                })
                .AddErrorFilter(error =>
                {
#if RELEASE
                    error = error.RemoveExtension("stackTrace");
#endif

                    if (error.Exception is DomainException exc)
                    {
                        return error.WithCode(exc.Code)
                        .WithMessage(exc.Message);
                    }

                    return error;
                })
                .AddQueryType<Query>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.MapHealthChecks("/health");

            app.UseMiddleware<ApiKeyMiddleware>();

            app.MapGraphQL();
            app.MapGraphQLAltair();

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}