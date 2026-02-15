namespace TimelessOps.Domain.Common;
public static class LabelNormalizer
{
    public static string? NormalizeScopeLabel(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return null;
        var s = raw.Trim();

        // Lowercase for consistency; you can also collapse multiple spaces if you want
        s = s.ToLowerInvariant();

        // Optional: collapse internal whitespace
        s = System.Text.RegularExpressions.Regex.Replace(s, @"\s+", " ");

        return s.Length == 0 ? null : s;
    }
}