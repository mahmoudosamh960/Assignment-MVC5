using Assignment_MVC5.ViewModels.Members;

namespace Assignment_MVC5.Services
{
    public interface IMemberService
    {
        IEnumerable<MemberViewModel> GetAll();

        MemberDetailsViewModel? GetMemberDetails(int id);

        UpdateMemberViewModel? GetForEdit(int id);

        Task<string?> CreateAsync(CreateMemberViewModel model);

        string? GetPhotoName(int id);

        string? Update(int id, UpdateMemberViewModel model);

        string? Delete(int id);
    }
}

