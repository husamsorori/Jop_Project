namespace Job_mvc.Models
{
    public class JobRecommendationResponse
    {
        public Job_advertisement Job { get; set; }
        public double MatchPercentage { get; set; }
        public SimilarityDetails SimilarityDetails { get; set; }
        public MatchingExperience MatchingExperience { get; set; }
    }

    public class SimilarityDetails
    {
        public double TypeWork { get; set; }
        public double Location { get; set; }
        public double Special { get; set; }
        public double JobTitle { get; set; }
        public double Experience { get; set; }
    }

    public class MatchingExperience
    {
        public string CompanyName { get; set; }
        public string ExperienceTitle { get; set; }
        public string Duration { get; set; }
        public double TitleMatchScore { get; set; }
        public double DurationMatchScore { get; set; }
    }
}
