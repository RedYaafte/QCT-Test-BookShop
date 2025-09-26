
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Data.Entity;
using Newtonsoft.Json;

namespace Bookstore.Web
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add connection string from Web.config
            builder.Configuration.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
            builder.Configuration.AddEnvironmentVariables();

            // Configure connection string for EntityFramework 6
            var connectionString = builder.Configuration.GetConnectionString("BookstoreDatabaseConnection") ??
                "Server=(localdb)\\MSSQLLocalDB;Initial Catalog=BookStoreClassic;MultipleActiveResultSets=true;Integrated Security=SSPI;";

            // Configure Entity Framework 6
            System.Data.Entity.Database.SetInitializer<System.Data.Entity.DbContext>(null);

            // Add app settings
            builder.Services.Configure<AppSettings>(builder.Configuration.GetSection("AppSettings"));

            // Add services to the container
            builder.Services.AddControllersWithViews()
                .AddNewtonsoftJson(options =>
                {
                    options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
                });
            builder.Services.AddRazorPages();
            builder.Services.AddDistributedMemoryCache();
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            // Add logging
            builder.Logging.ClearProviders();
            builder.Logging.AddConsole();
            builder.Logging.AddDebug();

            var app = builder.Build();

            // Configure the HTTP request pipeline
            if (app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();
            app.UseSession();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");
                endpoints.MapRazorPages();
            });

            // Global error handling
            app.Use(async (context, next) =>
            {
                try
                {
                    await next();
                }
                catch (Exception ex)
                {
                    var logger = context.RequestServices.GetService<ILogger<Program>>();
                    logger?.LogError(ex, "An unhandled exception occurred");
                    throw;
                }
            });

            app.Run();
        }
    }

    public class AppSettings
    {
        public string Environment { get; set; } = "Development";
        public ServiceSettings Services { get; set; } = new ServiceSettings();
        public AuthenticationSettings Authentication { get; set; } = new AuthenticationSettings();
        public FileSettings Files { get; set; } = new FileSettings();
        public bool ClientValidationEnabled { get; set; } = true;
    }

    public class ServiceSettings
    {
        public string Authentication { get; set; } = "local";
        public string Database { get; set; } = "local";
        public string FileService { get; set; } = "local";
        public string ImageValidationService { get; set; } = "local";
        public string LoggingService { get; set; } = "local";
    }

    public class AuthenticationSettings
    {
        public CognitoSettings Cognito { get; set; } = new CognitoSettings();
    }

    public class CognitoSettings
    {
        public string LocalClientId { get; set; } = "";
        public string AppRunnerClientId { get; set; } = "";
        public string MetadataAddress { get; set; } = "";
        public string CognitoDomain { get; set; } = "";
    }

    public class FileSettings
    {
        public string BucketName { get; set; } = "";
        public string CloudFrontDomain { get; set; } = "";
    }
}
