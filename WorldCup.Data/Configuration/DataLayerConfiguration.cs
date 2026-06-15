using System.Text.Json;
using System.Text.Json.Serialization;
using WorldCup.Data.Enums;
namespace WorldCup.Data.Configuration;

public sealed class DataLayerConfiguration
{
    public DataSourceMode DataSourceMode { get; set; } = DataSourceMode.Api;

    public static DataLayerConfiguration Load()
    {
        var path = WorldCupPaths.Resolve("config/settings.json");
        if (!File.Exists(path))
        {
            return new DataLayerConfiguration();
        }

        var json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<DataLayerConfiguration>(json, JsonOptions) ?? new DataLayerConfiguration();
    }
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase, allowIntegerValues: false) }
    };
}
