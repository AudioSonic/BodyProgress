using BodyProgress.Server.Data.Enums;

namespace BodyProgress.Server.Data
{
    public class UserProfile
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string MailAdress { get; set; } = string.Empty;
        public DateOnly DateOfBirth { get; set; }
        public string? ProfilePicture {  get; set; }
        public decimal Height { get; set; }
        public decimal StartBodyFat { get; set; }
        public decimal StartBodyWeight { get; set; }
        public int Age { get; set; }
        public Gender Gender { get; set; }
        public DateTime BeginnDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal? WeightGoal { get; set; }
        public decimal? BodyFatGoal { get; set; }

        public IList<Measurement> Measurements { get; set; } = [];
    }
}
