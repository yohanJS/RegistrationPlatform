using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace RegistrationPlatform.Core.EFModels
{
    public class Registration
    {
        public int Id { get; set; }

        // Foreign key to Course, and Business
        public int CourseId { get; set; } 
        public int ScheduleId { get; set; }
        public int BusinessId { get; set; } 

        // Who registered
        [MaxLength(100)]
        public string StudentName { get; set; } = string.Empty;
        [MaxLength(100)]
        public string ParentName { get; set; } = string.Empty;

        // Contact
        [MaxLength(100)]
        public string Email { get; set; } = string.Empty;
        [MaxLength(20)]
        public string? PhoneNumber { get; set; } // Optional

        [MaxLength(20)]
        public string? PaymentStatus { get; set; } // e.g., Pending, Completed, Failed
        [Column(TypeName = "decimal(10,2)")]
        public decimal RegistrationFee { get; set; } = 0.0M; // Fee paid at registration

        [MaxLength(500)]
        public string? Notes { get; set; }

        // Navigation properties
        [ForeignKey("CourseId")]
        [JsonIgnore]
        public Course? Course { get; set; }

        // Navigation properties
        [ForeignKey("ScheduleId")]
        [JsonIgnore]
        public Schedule? Schedule { get; set; }

        [ForeignKey("BusinessId")]
        [JsonIgnore]
        public Business? Business { get; set; }

        // Timestamp
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}

