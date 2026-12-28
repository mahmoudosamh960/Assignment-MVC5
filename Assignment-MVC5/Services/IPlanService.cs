using Assignment_MVC5.ViewModels.Plans;

namespace Assignment_MVC5.Services
{
    public interface IPlanService
    {
        IEnumerable<PlanViewModel> GetAll();

        UpdatePlanViewModel? GetForEdit(int id);

        bool? Update(int id, UpdatePlanViewModel model);

        string? ToggleStatus(int id);
    }
}

