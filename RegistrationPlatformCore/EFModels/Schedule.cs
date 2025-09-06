using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace RegistrationPlatform.Core.EFModels
{
    public class Schedule
    {
        public int Id { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        // Foreign key to Course
        public int CourseId { get; set; }

        // Navigation properties
        [ForeignKey("CourseId")]
        [JsonIgnore]
        public Course? Course { get; set; }

        // A schedule can have multiple days
        public ICollection<ScheduleDay> Days { get; set; } = new List<ScheduleDay>();
    }
}
