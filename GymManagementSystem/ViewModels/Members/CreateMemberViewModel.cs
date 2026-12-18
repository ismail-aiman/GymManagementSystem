using GymManagementSystem.Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels.Members
{
    public class CreateMemberViewModel
    {
        [Required(ErrorMessage = "Photo is required")]
        [Display(Name = "Profile Photo")]
        public IFormFile PhotoFile { get; set; }
        [Required(ErrorMessage = "Name is Required")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Name Must Be Between 3 and 50 chars")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name can only contain letters amd spaces")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [StringLength(100, ErrorMessage = "Email can't be longer than 100 chars")]
        [EmailAddress(ErrorMessage = "Invalid Email format")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Phone is required")]
        [DataType(DataType.PhoneNumber)]
        [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Phone Number must be valid as egyptian numbers")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Date Of Birth is Required !")]
        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }
        public Gender Gender { get; set; }
        public int BuildingNumber { get; set; }
        public string Street { get; set; }
        public string City { get; set; }
    }
}
