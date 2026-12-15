using System.Net;
using System.Text.Json;

namespace AcademicManager.Services;

public static class ApiErrors
{
    public static async Task<string> ReadAsync(HttpResponseMessage response, string fallback = "Verifica los datos e inténtalo nuevamente.")
    {
        try
        {
            using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            var root = document.RootElement;

            if (root.TryGetProperty("message", out var message) && message.GetString() is { Length: > 0 } text)
                return text;

            if (root.TryGetProperty("errors", out var errors) && errors.ValueKind == JsonValueKind.Object)
            {
                foreach (var field in errors.EnumerateObject())
                    foreach (var error in field.Value.EnumerateArray())
                        if (error.GetString() is { Length: > 0 } validation) return validation;
            }
        }
        catch (JsonException) { }

        return response.StatusCode == HttpStatusCode.Conflict ? "El registro tiene información relacionada." : fallback;
    }
}
