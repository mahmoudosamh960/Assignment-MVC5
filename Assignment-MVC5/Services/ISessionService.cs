using Assignment_MVC5.ViewModels.Sessions;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Assignment_MVC5.Services
{
    public interface ISessionService
    {
        IEnumerable<SessionViewModel> GetAll();

        SessionViewModel? GetById(int id);

        SessionFormViewModel? GetForEdit(int id);

        SelectList GetTrainers();

        string? Create(SessionFormViewModel model);

        string? Update(int id, SessionFormViewModel model);

        string? Delete(int id);
    }
}

