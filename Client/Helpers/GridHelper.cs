using System.Text.Json;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Client;

public static class GridHelper
{
    public static string GetCellValue(Dictionary<string, JsonElement> row, string key)
    {
        if (!row.TryGetValue(key, out var value) || value.ValueKind == JsonValueKind.Null)
            return "";

        return value.ToString();
    }

}