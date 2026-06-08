namespace NaukriClone.Api.Helpers;

public static class IdHelper
{
    public static string ToExternalId(Guid id, string prefix) =>
        $"{prefix}_{id:N}"[..Math.Min(prefix.Length + 1 + 12, prefix.Length + 1 + 32)];

    public static Guid FromExternalId(string externalId) =>
        Guid.TryParse(externalId.Contains('_') ? externalId.Split('_', 2)[1] : externalId, out var g)
            ? g
            : throw new ArgumentException("Invalid external ID format");

    public static bool TryParseExternalId(string externalId, out Guid guid)
    {
        guid = Guid.Empty;
        if (string.IsNullOrWhiteSpace(externalId)) return false;
        var idPart = externalId.Contains('_') ? externalId.Split('_', 2)[1] : externalId;
        return Guid.TryParse(idPart, out guid);
    }
}
