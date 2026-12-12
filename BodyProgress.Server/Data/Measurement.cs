namespace BodyProgress.Server.Data
{
    public class Measurement
    {
        public int Id { get; set; }
        public DateTime Date {  get; set; } = DateTime.Now;
        public decimal Weight { get; set; } = decimal.Zero;
        public decimal BodyFat { get; set; } = decimal.Zero;
        public decimal? Waist { get; set; }
        public decimal? Chest { get; set; }
        public decimal? Biceps { get; set; }
        public decimal? Hips { get; set; }
        public decimal? Thigh { get; set; }
        public decimal? Calf { get; set; }

        public int UserProfiletId { get; set; }
        public UserProfile? UserProfile { get; set; }
        public IList<ProgressPhoto> ProgressPhotos { get; set; } = [];
    }
}
