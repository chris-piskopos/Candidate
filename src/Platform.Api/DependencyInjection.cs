using System.Reflection;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.Extensions.Options;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Serilog;
using Scalar.AspNetCore;
using FluentValidation;
using SharpGrip.FluentValidation.AutoValidation.Mvc.Extensions;
using Platform.Shared.Extensions;
using Platform.Api.Configuration;
using Platform.Api.Infrastructure.Data;
using Platform.Api.Infrastructure.Services;

namespace Platform.Api;

public static class DependencyInjection
{
    public static IServiceCollection AddAPIServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddAPI(configuration)
            .ConfigureSettings(configuration)
            .AddDatabase(configuration)
            .AddServices();

        return services;
    }

    private static IServiceCollection AddAPI(this IServiceCollection services, IConfiguration configuration)
    {
        // Add CORS
        services.AddCORS();

        // Add Response Compression
        services.AddResponseCompression();

        // Add Controllers & Common Services
        services.AddControllers()
            .AddNewtonsoftJson(x => x.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore)
            .AddJsonOptions(x => x.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles)
            .AddDefaultServices();

        var appSettings = configuration.GetSectionOf<ApplicationSettings>();

        var assemblyInfo = Assembly.GetExecutingAssembly().GetAssemblyInfo();

        // Add OpenApi
        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        services.AddOpenApi("v1", options =>
        {
            options.AddDocumentTransformer((document, context, cancellationToken) =>
            {
                document.Info.Title = appSettings.Name; // assemblyInfo.Product;
                document.Info.Description = assemblyInfo.Description;
                document.Info.Version = assemblyInfo.Version;
                //document.Info.Contact = new OpenApiContact { Name = "Test", Email = "test@test.com" };
                return Task.CompletedTask;
            });
        });

        return services;
    }

    private static IServiceCollection ConfigureSettings(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<ApplicationSettings>(configuration.GetSection(nameof(ApplicationSettings)))
            .AddSingleton(s => s.GetRequiredService<IOptions<ApplicationSettings>>().Value);
        return services;
    }

    private static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        var appSettings = configuration.GetSectionOf<ApplicationSettings>();
        if (appSettings.InMemoryDB)
        {
            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseInMemoryDatabase("testdb");
                options.EnableSensitiveDataLogging();
            });
        }
        else
            services.AddSqlServerDatabase<AppDbContext>(configuration, "DefaultConnection");
        services.AddScoped<AppDbContextInitializer>();
        return services;
    }

    private static IServiceCollection AddServices(this IServiceCollection services)
    {
        // Add Services
        services.AddScoped<ICandidateService, CandidateService>();
        services.AddScoped<IDegreeService, DegreeService>();

        // Add Other Services
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
        services.AddFluentValidationAutoValidation();

        return services;
    }

    public static WebApplication ConfigureAPI(this WebApplication app, IConfiguration configuration)
    {
        // Applies forwarded headers
        app.UseForwardedHeaders(new ForwardedHeadersOptions
        {
            ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
        });

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment() || app.Environment.IsStaging())
        {
            app.MapScalarApiReference(); // scalar/v1
            app.MapOpenApi(); // openapi/v1.json
        }

        app.UseHttpsRedirection();

        // Use Serilog Request Logging
        app.UseSerilogRequestLogging();

        // Use Error Handling Middleware
        app.UseErrorHandling();

        app.UseCORS();
        app.UseResponseCompression();
        app.UseApplicationLifetime();

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();

        return app;
    }
}
