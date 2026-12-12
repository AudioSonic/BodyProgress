using BodyProgress.Server.Data.Enums;

namespace BodyProgress.Server.Data
{
    public class ProgressPhoto
    {
        public int Id { get; set; }
        public PhotoType PhotoType { get; set; }
        public string StorageKey { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public int MeasurementId { get; set; }
        public Measurement? Measurement { get; set; }

    }
}
