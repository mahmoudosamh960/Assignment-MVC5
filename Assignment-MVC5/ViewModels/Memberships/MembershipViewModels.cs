using System.ComponentModel.DataAnnotations;

namespace Assignment_MVC5.ViewModels.Memberships
{
    public class MembershipViewModel
    {
        public int Id { get; set; }
        public int MemberId { get; set; }
        public string MemberName { get; set; } = null!;
        public string PlanName { get; set; } = null!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int RemainingDays { get; set; }
        public string Status { get; set; } = null!;
    }

    // Views/Membership/Create.cshtml uses CreateMemberShipViewModel
    public class CreateMemberShipViewModel
    {
        [Required(ErrorMessage = "Choose a member")]
        [Display(Name = "Member")]
        public int MemberId { get; set; }

        [Required(ErrorMessage = "Choose a plan")]
        [Display(Name = "Plan")]
        public int PlanId { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Start Date")]
        public DateTime? StartDate { get; set; }
    }
}
