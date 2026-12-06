namespace BodyProgress.Server.Data
{
    public class Milestone
    {
        public int Id { get; set; } 
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime CompletedAt { get; set; }
        public DateTime EstimatedDate { get; set; }
        public decimal EstimatedWeightLoss { get; set; }
        public int CurrentMeasure { get; set; }
        public int TotalMeasure { get; set; }
    }
}
