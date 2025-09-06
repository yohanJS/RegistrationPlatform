using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace RegistrationPlatform.Core.EFModels
{
    public class Course
    {
        public int Id { get; set; }
        public int BusinessId { get; set; } // Foreign key to Business
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        [MaxLength(200)]
        public string Description { get; set; } = string.Empty;
        [Column(TypeName = "decimal(10,2)")]
        public decimal Price { get; set; } = 0.0M; // Price of the course
        [MaxLength(50)]
        public int Capacity { get; set; } = 0; // Maximum number of students allowed
        public bool IsActive { get; set; } = true; // Is the course currently active?

        // Navigation property
        [ForeignKey("BusinessId")]
        [JsonIgnore]
        public Business? Business { get; set; }

        // A Course has many Schedules
        [JsonIgnore]
        public ICollection<Schedule> Schedules { get; set; } = new List<Schedule>();

        [JsonIgnore]
        public ICollection<Registration>? Registrations { get; set; } = new List<Registration>();
    }
}
