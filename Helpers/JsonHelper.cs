using System.Text.Json;

namespace JobSearch.Helpers
{
    public static class JsonHelper
    {
        public static string GetString(JsonElement elem, string prop, string defaultVal = "-")
        {
            return elem.TryGetProperty(prop, out var val) && val.ValueKind == JsonValueKind.String
                ? val.GetString() ?? defaultVal
                : defaultVal;
        }

        public static string GetDateString(JsonElement elem, string prop)
        {
            if (!elem.TryGetProperty(prop, out var val)) return "-";
            if (val.ValueKind == JsonValueKind.String)
            {
                string raw = val.GetString() ?? "";
                if (DateTime.TryParse(raw, out var dt))
                    return dt.ToString("yyyy-MM-dd");
                return raw;
            }
            return "-";
        }
    }
}
