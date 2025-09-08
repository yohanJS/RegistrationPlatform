using System.ComponentModel.DataAnnotations;

namespace RegistrationPlatform.API.DTOModels
{
    public class BusinessDto
    {
        [Required(ErrorMessage = "Business name is required.")]
        [StringLength(100, ErrorMessage = "Business name cannot exceed 100 characters.")]
        public string Name { get; set; } = string.Empty;

        [StringLength(200, ErrorMessage = "Address cannot exceed 200 characters.")]
        public string Address { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        [StringLength(150, ErrorMessage = "Email cannot exceed 150 characters.")]
        public string Email { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Invalid phone number format.")]
        [StringLength(15, ErrorMessage = "Phone number cannot exceed 15 characters.")]
        public string Phone { get; set; } = string.Empty;

        [StringLength(50, ErrorMessage = "Tax ID cannot exceed 50 characters.")]
        public string TaxId { get; set; } = string.Empty;

        [Url(ErrorMessage = "Invalid website URL format.")]
        [StringLength(200, ErrorMessage = "Website URL cannot exceed 200 characters.")]
        public string WebsiteUrl { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Category is required.")]
        [StringLength(100, ErrorMessage = "Category cannot exceed 100 characters.")]
        public string Category { get; set; } = string.Empty;
    }
}
