namespace BodyProgress.Server.Data
{
    public class DailyTask
    {
        public int Id { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
        public bool Nutrition { get; set; } = false;
        public bool Cardio { get; set; } = false;
        public bool StrengthTraining { get; set; } = false;
    }
}
