using Microsoft.OpenApi.Models;
using SchoolManagement.API.Extensions;
using SchoolManagement.API.Middleware;
using SchoolManagement.Business;
using SchoolManagement.Data;
using SchoolManagement.Repository;
using Serilog;

namespace SchoolManagement.API;

public class Program
{
    public static async Task Main(string[] args)
    {
        Log.Logger = new LoggerConfiguration()
            .WriteTo.Console()
            .CreateBootstrapLogger();

        try
        {
            // Render free instances hit Linux inotify limits if config file watching is enabled.
            Environment.SetEnvironmentVariable("DOTNET_HOSTBUILDER__RELOADCONFIGONCHANGE", "false");

            var builder = WebApplication.CreateBuilder(args);

            builder.Host.UseSerilog((context, services, configuration) =>
                configuration
                    .ReadFrom.Configuration(context.Configuration)
                    .ReadFrom.Services(services)
                    .Enrich.FromLogContext()
                    .WriteTo.Console());

            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Database connection string is missing.");

            builder.Services.AddDataLayer(connectionString);
            builder.Services.AddRepositoryLayer();
            builder.Services.AddBusinessLayer(builder.Configuration);
            builder.Services.AddJwtAuthentication(builder.Configuration);

            builder.Services.AddControllers();

            builder.Services.AddEndpointsApiExplorer();

            builder.Services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "School Management API",
                    Version = "v1",
                    Description = "Open Schooling Management System - ASP.NET Core 9 Web API"
                });

                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Enter JWT token as: Bearer {token}"
                });

                options.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        Array.Empty<string>()
                    }
                });
            });

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("FrontendPolicy", policy =>
                {
                    var allowedOrigins = (builder.Configuration.GetSection("AllowedOrigins").Get<string[]>()
                            ?? Array.Empty<string>())
                        .Where(o => !string.IsNullOrWhiteSpace(o))
                        .Select(o => o.Trim().TrimEnd('/'))
                        .Distinct(StringComparer.OrdinalIgnoreCase)
                        .ToArray();

                    if (allowedOrigins.Length == 0)
                    {
                        allowedOrigins = ["http://localhost:4200", "https://s-chool-management-fe-angular.vercel.app"];
                    }

                    // Angular may use a non-default port (e.g. 57230) when 4200 is busy.
                    if (builder.Environment.IsDevelopment())
                    {
                        policy.SetIsOriginAllowed(origin =>
                        {
                            if (string.IsNullOrWhiteSpace(origin))
                            {
                                return false;
                            }

                            if (allowedOrigins.Contains(origin, StringComparer.OrdinalIgnoreCase))
                            {
                                return true;
                            }

                            return Uri.TryCreate(origin, UriKind.Absolute, out var uri)
                                && (uri.Host is "localhost" or "127.0.0.1");
                        });
                    }
                    else
                    {
                        policy.WithOrigins(allowedOrigins);
                    }

                    policy.AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowCredentials();
                });
            });

            // Render injects PORT; bind explicitly so health checks succeed.
            var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
            builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

            var app = builder.Build();

            Console.WriteLine("------------------------------------------");
            Console.WriteLine($"Environment : {app.Environment.EnvironmentName}");
            Console.WriteLine($"Listening on : http://0.0.0.0:{port}");
            Console.WriteLine("------------------------------------------");

            await DbInitializer.SeedAsync(app.Services);

            app.UseMiddleware<ExceptionHandlingMiddleware>();

            app.UseSerilogRequestLogging();

            // Always enable Swagger
            app.UseSwagger();

            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "School Management API V1");
                c.RoutePrefix = "swagger";
            });

            // Render terminates HTTPS; skip redirect to avoid broken API calls.
            if (!app.Environment.IsProduction())
            {
                app.UseHttpsRedirection();
            }

            app.UseCors("FrontendPolicy");

            app.UseAuthentication();

            app.UseAuthorization();

            app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));
            app.MapGet("/", () => Results.Ok(new
            {
                service = "SchoolManagement API",
                status = "running",
                swagger = "/swagger"
            }));

            app.MapControllers();

            app.Lifetime.ApplicationStarted.Register(() =>
            {
                Console.WriteLine("------------------------------------------");
                Console.WriteLine("Application Started Successfully");
                Console.WriteLine("Swagger URL: /swagger");
                Console.WriteLine("Health URL: /health");
                Console.WriteLine("------------------------------------------");
            });

            await app.RunAsync();
        }
        catch (Exception ex) when (ex is not HostAbortedException)
        {
            Log.Fatal(ex, "Application terminated unexpectedly.");
            throw;
        }
        finally
        {
            await Log.CloseAndFlushAsync();
        }
    }
}