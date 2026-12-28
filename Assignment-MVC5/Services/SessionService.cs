using Assignment_MVC5.Models;
using Assignment_MVC5.Repositories;
using Assignment_MVC5.ViewModels.Sessions;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Assignment_MVC5.Services
{
    public class SessionService : ISessionService
    {
        private readonly ISessionRepository _sessionRepository;
        private readonly ITrainerRepository _trainerRepository;

        public SessionService(ISessionRepository sessionRepository, ITrainerRepository trainerRepository)
        {
            _sessionRepository = sessionRepository;
            _trainerRepository = trainerRepository;
        }

        public IEnumerable<SessionViewModel> GetAll()
        {
            return _sessionRepository.GetAllWithTrainer().Select(Map);
        }

        public SessionViewModel? GetById(int id)
        {
            var session = _sessionRepository.GetById(id);
            return session is null ? null : Map(session);
        }

        public SessionFormViewModel? GetForEdit(int id)
        {
            var session = _sessionRepository.GetById(id);
            if (session is null || Status(session) != "Upcoming")
            {
                return null;
            }

            return new SessionFormViewModel
            {
                Description = session.Description,
                TrainerId = session.TrainerId,
                StartDate = session.StartDate,
                EndDate = session.EndDate,
                Capacity = session.Capacity
            };
        }

        public SelectList GetTrainers()
        {
            return new SelectList(_trainerRepository.GetAll().Select(t => new { t.Id, t.Name }), "Id", "Name");
        }

        public string? Create(SessionFormViewModel model)
        {
            var error = Validate(model, null);
            if (error is not null)
            {
                return error;
            }

            _sessionRepository.Add(new Session
            {
                Description = model.Description,
                TrainerId = model.TrainerId,
                StartDate = model.StartDate!.Value,
                EndDate = model.EndDate!.Value,
                Capacity = model.Capacity,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            });
            return null;
        }

        public string? Update(int id, SessionFormViewModel model)
        {
            var session = _sessionRepository.GetById(id);
            if (session is null)
            {
                return "Session was not found.";
            }

            if (Status(session) != "Upcoming")
            {
                return "Only upcoming sessions can be edited.";
            }

            var error = Validate(model, id);
            if (error is not null)
            {
                return error;
            }

            session.Description = model.Description;
            session.TrainerId = model.TrainerId;
            session.StartDate = model.StartDate!.Value;
            session.EndDate = model.EndDate!.Value;
            session.Capacity = model.Capacity;
            session.UpdatedAt = DateTime.Now;
            _sessionRepository.Update(session);
            return null;
        }

        public string? Delete(int id)
        {
            var session = _sessionRepository.GetById(id);
            if (session is null)
            {
                return "Session was not found.";
            }

            if (Status(session) == "Ongoing")
            {
                return "Ongoing sessions can't be deleted.";
            }

            _sessionRepository.Delete(session);
            return null;
        }

        private string? Validate(SessionFormViewModel model, int? excludeId)
        {
            if (_trainerRepository.GetById(model.TrainerId) is null)
            {
                return "Trainer was not found.";
            }

            if (_sessionRepository.TrainerHasOverlap(model.TrainerId, model.StartDate!.Value, model.EndDate!.Value, excludeId))
            {
                return "A trainer can't run two sessions at the same time.";
            }

            return null;
        }

        private static SessionViewModel Map(Session session)
        {
            return new SessionViewModel
            {
                Id = session.Id,
                Description = session.Description,
                TrainerName = session.Trainer.Name,
                StartDate = session.StartDate,
                EndDate = session.EndDate,
                Capacity = session.Capacity,
                Status = Status(session)
            };
        }

        private static string Status(Session session)
        {
            var now = DateTime.Now;
            if (session.StartDate > now) return "Upcoming";
            if (session.EndDate > now) return "Ongoing";
            return "Completed";
        }
    }
}

