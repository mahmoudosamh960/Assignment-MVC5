using Assignment_MVC5.ViewModels.Trainers;

namespace Assignment_MVC5.Services
{
    public interface ITrainerService
    {
        IEnumerable<TrainerViewModel> GetAll();

        TrainerViewModel? GetDetails(int id);

        TrainerToUpdateViewModel? GetForEdit(int id);

        string? Create(CreateTrainerViewModel model);

        string? Update(int id, TrainerToUpdateViewModel model);

        string? Delete(int id);
    }
}

