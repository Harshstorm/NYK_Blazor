using System;

public static class ShortGuid
{
    public static string Encode(Guid guid)
    {
        return Convert.ToBase64String(guid.ToByteArray())
            .TrimEnd('=')         
            .Replace('+', '-')
            .Replace('/', '_');
    }

    public static Guid Decode(string shortId)
    {
        if (TryDecode(shortId, out var guid))
            return guid;

        throw new FormatException("The short organisation ID is invalid.");
    }

    public static bool TryDecode(string? shortId, out Guid guid)
    {
        guid = default;
        if (string.IsNullOrWhiteSpace(shortId))
            return false;

        try
        {
            var base64 = shortId
                .Replace('-', '+')
                .Replace('_', '/') + "==";
            var bytes = Convert.FromBase64String(base64);
            if (bytes.Length != 16)
                return false;

            guid = new Guid(bytes);
            return true;
        }
        catch (FormatException)
        {
            return false;
        }
    }
}