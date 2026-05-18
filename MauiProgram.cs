using Microsoft.Extensions.Logging;
using achicaizaS5.Repositories;

namespace achicaizaS5
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();

            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            // Ruta BD
            string dbPath =
                Path.Combine(FileSystem.AppDataDirectory,
                "Personas.db3");

            // Registrar repositorio
            builder.Services.AddSingleton<PersonaRepository>(
                s => new PersonaRepository(dbPath));

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}