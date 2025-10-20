using System.Reflection;
using System.Text.Json;
using CommunityToolkit.Maui;
using ControleFinanceiro.App.Models;
using ControleFinanceiro.App.Services;
using ControleFinanceiro.App.Services.Database;
using ControleFinanceiro.Domain.Core.Data;
using ControleFinanceiro.Infra.CrossCutting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace ControleFinanceiro.App
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();

            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                });

            var sourcePath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
            var targetPath = Path.Combine(FileSystem.AppDataDirectory, "appsettings.json");

            bool copyFile = true;

            if (File.Exists(targetPath))
            {
                try
                {
                    var targetJson = File.ReadAllText(targetPath);
                    var targetDoc = JsonDocument.Parse(targetJson);

                    var targetVersion = targetDoc.RootElement
                        .GetProperty("Settings")
                        .GetProperty("ConfigVersion")
                        .GetInt32();

                    var sourceJson = File.ReadAllText(sourcePath);
                    var sourceDoc = JsonDocument.Parse(sourceJson);

                    var sourceVersion = sourceDoc.RootElement
                        .GetProperty("Settings")
                        .GetProperty("ConfigVersion")
                        .GetInt32();

                    // só copia se a versão embutida for maior
                    copyFile = sourceVersion > targetVersion;
                }
                catch
                {
                    copyFile = true;
                }
            }

            if (copyFile)
            {
                var assembly = Assembly.GetExecutingAssembly();
                var resourceName = assembly.GetManifestResourceNames()
                    .FirstOrDefault(x => x.EndsWith("appsettings.json"));

                using var resourceStream = assembly.GetManifestResourceStream(resourceName!);
                using var fileStream = File.Create(targetPath);
                resourceStream!.CopyTo(fileStream);
            }

            builder.Configuration.AddJsonFile(targetPath, optional: false, reloadOnChange: true);

            var settings = builder.Configuration.GetSection("Settings").Get<Settings>();

            builder.Services.AddMauiBlazorWebView();

            builder.Services.AddSingleton(settings!);
            builder.Services.AddScoped<JSService>();
            builder.Services.AddScoped<HttpClient>();
            builder.Services.AddScoped<ConferenceState>();
            builder.Services.AddScoped<IDatabaseService, DatabaseService>();
            builder.Services.AddServices();

#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}