using RegistrationPlatform.Core.EFModels;
using System.ComponentModel.DataAnnotations;

namespace RegistrationPlatform.API.DTOModels
{
    public class RegistrationDto
    {
        [Required]
        public string BusinessName { get; set; } = string.Empty;
        [Required]
        public string StudentName { get; set; } = string.Empty;
        [Required]
        public string ParentName { get; set; } = string.Empty;
        [Required]
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; } // Optional
        public string? Notes { get; set; } // Optional
        [Required]
        public string CourseName { get; set; } = string.Empty;
        [Required]
        public ScheduleDto Schedule { get; set; } = new ScheduleDto();
        public decimal RegistrationFee { get; set; } = 0.0M; // Fee paid at registration
        public string? PaymentStatus { get; set; }
    }
}

