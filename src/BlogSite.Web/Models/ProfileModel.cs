using System.ComponentModel.DataAnnotations;

namespace BlogSite.Web.Models
{
    public class ProfileModel
    {
        [Required(ErrorMessage = "First name is required")]
        [MinLength(2, ErrorMessage = "First name must be at least 2 characters")]
        [StringLength(150, ErrorMessage = "First name cannot exceed 150 characters")]
        [Display(Name = "First name")]
        public string FirstName { get; set; } = null!;

        [Required(ErrorMessage = "Last name is required")]
        [MinLength(2, ErrorMessage = "Last name must be at least 2 characters")]
        [StringLength(150, ErrorMessage = "Last name cannot exceed 150 characters")]
        [Display(Name = "Last name")]
        public string LastName { get; set; } = null!;

        [Required(ErrorMessage = "Date of birth is required")]
        [DataType(DataType.Date)]
        [Display(Name = "Date of birth")]
        public DateTime DateOfBirth { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Enter a valid email address")]
        [StringLength(256, ErrorMessage = "Email cannot exceed 256 characters")]
        [Display(Name = "Email address")]
        public string Email { get; set; } = null!;

        [Display(Name = "Member since")]
        public DateTime RegistrationDate { get; set; }
    }
}
