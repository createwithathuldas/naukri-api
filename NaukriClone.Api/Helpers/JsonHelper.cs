using System.Text.Json;

namespace NaukriClone.Api.Helpers;

public static class JsonHelper
{
    private static readonly JsonSerializerOptions Options = new() { PropertyNameCaseInsensitive = true };

    public static List<string> DeserializeList(string? json) =>
        string.IsNullOrWhiteSpace(json) ? [] : JsonSerializer.Deserialize<List<string>>(json, Options) ?? [];

    public static string SerializeList(IEnumerable<string> items) =>
        JsonSerializer.Serialize(items);

    public static T? Deserialize<T>(string? json) =>
        string.IsNullOrWhiteSpace(json) ? default : JsonSerializer.Deserialize<T>(json, Options);

    public static string Serialize<T>(T obj) => JsonSerializer.Serialize(obj);
}
