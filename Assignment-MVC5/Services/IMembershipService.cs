using Assignment_MVC5.ViewModels.Memberships;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Assignment_MVC5.Services
{
    public interface IMembershipService
    {
        IEnumerable<MembershipViewModel> GetAll();

        SelectList GetMembersWithoutCurrentMembership(int? selectedId = null);

        SelectList GetActivePlans();

        string? Create(CreateMemberShipViewModel model);

        string? Cancel(int memberId);
    }
}

