using System.ComponentModel.DataAnnotations;

namespace Assignment_MVC5.ViewModels.Members
{
    // MemberEdit template fields: Name (hidden), Email, Phone, BuildingNumber, Street, City.
    public class UpdateMemberViewModel
    {
        public string Name { get; set; } = null!;

        [Required(ErrorMessage = "Email is required")]
        [StringLength(100, ErrorMessage = "Email can't be longer than 100 chars")]
        [EmailAddress(ErrorMessage = "Invalid Email format")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Phone is required")]
        [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Phone Number must be valid as egyptian numbers")]
        public string Phone { get; set; } = null!;

        public int BuildingNumber { get; set; }

        public string Street { get; set; } = null!;

        public string City { get; set; } = null!;
    }
}
