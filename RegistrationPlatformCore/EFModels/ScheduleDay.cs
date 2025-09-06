using System.ComponentModel.DataAnnotations.Schema;

namespace RegistrationPlatform.Core.EFModels
{
    public class ScheduleDay
    {
        public int Id { get; set; }
        public int ScheduleId { get; set; }
        public string? DayOfWeek { get; set; }

        [ForeignKey("ScheduleId")]
        public Schedule Schedule { get; set; } = null!;
    }

}
