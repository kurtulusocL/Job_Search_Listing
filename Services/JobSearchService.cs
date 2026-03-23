using System.Text.Json;
using JobSearch.Configuration;
using JobSearch.Helpers;
using JobSearch.Models;

namespace JobSearch.Services
{
    public class JobSearchService
    {
        private readonly ApiSettings _apiSettings;

        public JobSearchService(ApiSettings apiSettings)
        {
            _apiSettings = apiSettings;
        }

        public async Task<List<JobListing>> SearchAsync(string position, string location)
        {
            string countryCode = Constants.Countries.CodeMap.ContainsKey(location)
                ? Constants.Countries.CodeMap[location]
                : "us";

            string url = BuildUrl(position, location, countryCode);
            string body = await SendRequestAsync(url);
            return ParseJobs(body);
        }

        private string BuildUrl(string position, string location, string countryCode)
        {
            var parameters = new Dictionary<string, string>
            {
                { "query",     $"{position} jobs {location}" },
                { "page",      "1"                           },
                { "num_pages", "5"                           },
                { "country",   countryCode                   },
                { "date_posted", "all"                       }
            };
            string queryString = string.Join("&", parameters.Select(p => $"{p.Key}={Uri.EscapeDataString(p.Value)}"));
            return $"{_apiSettings.BaseUrl}?{queryString}";
        }

        private async Task<string> SendRequestAsync(string url)
        {
            using var client = new HttpClient();

            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri(url),
                Headers =
                {
                    { "x-rapidapi-key",  _apiSettings.RapidApiKey  },
                    { "x-rapidapi-host", _apiSettings.RapidApiHost }
                }
            };

            using var response = await client.SendAsync(request);
            string body = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException(
                    $"HTTP {(int)response.StatusCode} - {response.ReasonPhrase}\n\n" +
                    $"{(body.Length > 1000 ? body.Substring(0, 1000) : body)}");

            return body;
        }

        private List<JobListing> ParseJobs(string body)
        {
            var result = new List<JobListing>();

            using var doc = JsonDocument.Parse(body);
            var root = doc.RootElement;

            if (root.TryGetProperty("status", out var statusProp) &&
                statusProp.GetString() != "OK")
                throw new Exception($"API status: {statusProp.GetString()}");

            if (!root.TryGetProperty("data", out var dataArray) ||
                dataArray.ValueKind != JsonValueKind.Array)
                throw new Exception("'data' field was not found.");

            foreach (var job in dataArray.EnumerateArray())
            {
                var listing = new JobListing
                {
                    Title = JsonHelper.GetString(job, "job_title"),
                    Location = $"{JsonHelper.GetString(job, "job_city")}, {JsonHelper.GetString(job, "job_country")}".Trim(' ', ','),
                    Publisher = JsonHelper.GetString(job, "job_publisher"),
                    Company = JsonHelper.GetString(job, "employer_name"),
                    PostedDate = JsonHelper.GetDateString(job, "job_posted_at_datetime_utc"),
                    ExpiryDate = JsonHelper.GetDateString(job, "job_offer_expiration_datetime_utc"),
                    ApplyUrl = JsonHelper.GetString(job, "job_apply_link"),
                    HasSponsor = SponsorChecker.Check(JsonHelper.GetString(job, "job_description"))
                };

                result.Add(listing);
            }
            return result;
        }
    }
}
