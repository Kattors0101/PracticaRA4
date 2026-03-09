using System.Text.Json;
using System.Reflection;

namespace PracticaRA4.model;

public class servicioSerie
{
    public static async Task<List<Serie>> GetSeriesAsync()
    {
        
        using var stream = await FileSystem.OpenAppPackageFileAsync("series.json");
        using var reader = new StreamReader(stream);
        var contenido = await reader.ReadToEndAsync();

        return JsonSerializer.Deserialize<List<Serie>>(contenido, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });
    }
}