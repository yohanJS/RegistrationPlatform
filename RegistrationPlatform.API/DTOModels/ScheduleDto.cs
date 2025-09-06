namespace RegistrationPlatform.API.DTOModels
{
    public class ScheduleDto
    {
        public ScheduleDayDto ScheduleDay { get; set; } = new ScheduleDayDto();
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
