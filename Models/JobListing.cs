
namespace JobSearch.Models
{
    public class JobListing
    {
        public string Title { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string Publisher { get; set; } = string.Empty;
        public string Company { get; set; } = string.Empty;
        public string PostedDate { get; set; } = string.Empty;
        public string ExpiryDate { get; set; } = string.Empty;
        public string ApplyUrl { get; set; } = string.Empty;
        public bool HasSponsor { get; set; }
    }
}
