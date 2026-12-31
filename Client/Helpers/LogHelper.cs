using System.Diagnostics;
using System.Text.Json;

namespace NYK_Blazor_Frontend.Services
{
    public static class LogHelper
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true
        };

        public static void Out(object? data, string? label = null, ILogger logger = null)
        {
            string formatted = FormatData(data);
            string message = string.IsNullOrWhiteSpace(label)
                ? formatted
                : $"[{label}] {formatted}";

            // 1. Shows in Visual Studio -> Output -> Debug (while debugging)
            Debug.WriteLine(message);

            // 2. Shows in Kestrel / console window (when running via console/dotnet run)
            Console.WriteLine(message);

            // 3. Optional: also routes through ASP.NET Core ILogger if passed
            logger?.LogInformation("{LogMessage}", message);
        }

        private static string FormatData(object? data)
        {
            if (data is null)
            {
                return "null";
            }

            if (data is string or int or long or double or decimal or bool or Guid or DateTime)
            {
                return data.ToString() ?? "null";
            }

            try
            {
                return JsonSerializer.Serialize(data, JsonOptions);
            }
            catch (Exception ex)
            {
                return $"{data} (Serialization fallback: {ex.Message})";
            }
        }

    }
}
