using JobSearch.Constants;

namespace JobSearch.Helpers
{
    public static class SponsorChecker
    {
        public static bool Check(string description)
        {
            string desc = description.ToLower();
            return SponsorKeywords.Keywords.Any(keyword => desc.Contains(keyword));
        }
    }
}
