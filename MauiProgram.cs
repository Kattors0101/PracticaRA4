using Microsoft.Extensions.Logging;
using PracticaRA4.model;

namespace PracticaRA4
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder.UseMauiApp<App>();

            builder.Services.AddSingleton<servicioSerie>();
            builder.Services.AddTransient<SerieViewModel>();
            builder.Services.AddTransient<MainPage>();

            return builder.Build();
        }
    }
}
