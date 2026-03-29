using System.Text.RegularExpressions;

namespace BarberShop.Application.Util;

public static class TemplateHelper
{
    /// <summary>
    /// Replaces all {{key}} placeholders in a template string with values from the provided dictionary.
    /// </summary>
    /// <param name="template">The string containing {{key}} placeholders.</param>
    /// <param name="values">A dictionary mapping placeholder names to their replacement values.</param>
    /// <returns>The interpolated string with all known placeholders replaced.</returns>
    public static string Interpolate(string template, Dictionary<string, string> values)
    {
        if (string.IsNullOrEmpty(template) || values == null || values.Count == 0)
            return template;

        return Regex.Replace(template, @"\{\{(\w+)\}\}", match =>
        {
            string key = match.Groups[1].Value;
            return values.TryGetValue(key, out string? value) ? value : match.Value;
        });
    }
}