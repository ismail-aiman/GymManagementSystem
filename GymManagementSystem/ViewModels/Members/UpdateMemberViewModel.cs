using GymManagementSystem.Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels.Members
{
    public class UpdateMemberViewModel
    {

        public string Name { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [StringLength(100, ErrorMessage = "Email can't be longer than 100 chars")]
        [EmailAddress(ErrorMessage = "Invalid Email format")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Phone is required")]
        [DataType(DataType.PhoneNumber)]
        [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Phone Number must be valid as egyptian numbers")]
        public string Phone { get; set; }

        public int BuildingNumber { get; set; }
        public string Street { get; set; }
        public string City { get; set; }
    }
}
