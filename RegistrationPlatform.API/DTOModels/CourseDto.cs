using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices;

namespace RegistrationPlatform.API.DTOModels
{
    public class CourseDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;
        [Required]
        public string Description { get; set; } = string.Empty;
        [Required]
        public List<string> DayOfWeek { get; set; } = new List<string>();
        [Required]
        public TimeSpan StartTime { get; set; } = TimeSpan.Zero;
        [Required]
        public TimeSpan EndTime { get; set; } = TimeSpan.Zero;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        [Required]
        public string Price { get; set; } = string.Empty;
        [Required]
        public string Capacity { get; set; } = "0";
        [Required]
        public string BusinessName { get; set; } = string.Empty;
    }
}
