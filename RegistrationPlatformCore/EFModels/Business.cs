using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace RegistrationPlatform.Core.EFModels
{
    public class Business
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        [MaxLength(200)]
        public string Address { get; set; } = string.Empty;
        [MaxLength(50)]
        public string Email { get; set; } = string.Empty;
        [MaxLength(20)]
        public string Phone { get; set; } = string.Empty;
        [MaxLength(50)]
        public string TaxId { get; set; } = string.Empty;
        [MaxLength(100)]
        public string WebsiteUrl { get; set; } = string.Empty;
        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;
        [MaxLength(50)]
        public string Category { get; set; } = string.Empty; // e.g., Karate, Painting, Dance
        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false; // Soft delete flag
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime LastUpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation property for services (one-to-many relationship)
        [JsonIgnore]
        public ICollection<Course>? Courses { get; set; } = new List<Course>(); 

        [JsonIgnore]
        public ICollection<Registration>? Registrations { get; set; } = new List<Registration>();
    }
}
