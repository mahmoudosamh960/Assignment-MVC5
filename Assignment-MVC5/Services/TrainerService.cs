using Assignment_MVC5.Repositories;
using Assignment_MVC5.ViewModels.Trainers;
using AutoMapper;

namespace Assignment_MVC5.Services
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepository _trainerRepository;
        private readonly IMapper _mapper;

        public TrainerService(ITrainerRepository trainerRepository, IMapper mapper)
        {
            _trainerRepository = trainerRepository;
            _mapper = mapper;
        }

        public IEnumerable<TrainerViewModel> GetAll()
        {
            return _mapper.Map<IEnumerable<TrainerViewModel>>(_trainerRepository.GetAll());
        }

        public TrainerViewModel? GetDetails(int id)
        {
            var trainer = _trainerRepository.GetById(id);
            return trainer is null ? null : _mapper.Map<TrainerViewModel>(trainer);
        }

        public TrainerToUpdateViewModel? GetForEdit(int id)
        {
            var trainer = _trainerRepository.GetById(id);
            return trainer is null ? null : _mapper.Map<TrainerToUpdateViewModel>(trainer);
        }

        public string? Create(CreateTrainerViewModel model)
        {
            if (_trainerRepository.EmailExists(model.Email))
            {
                return "Email is already used.";
            }

            if (_trainerRepository.PhoneExists(model.Phone))
            {
                return "Phone is already used.";
            }

            var trainer = _mapper.Map<Models.Trainer>(model);
            trainer.CreatedAt = DateTime.Now;
            trainer.UpdatedAt = DateTime.Now;
            _trainerRepository.Add(trainer);
            return null;
        }

        public string? Update(int id, TrainerToUpdateViewModel model)
        {
            var trainer = _trainerRepository.GetById(id);
            if (trainer is null)
            {
                return "Trainer was not found.";
            }

            if (_trainerRepository.EmailExists(model.Email, id))
            {
                return "Email is already used.";
            }

            if (_trainerRepository.PhoneExists(model.Phone, id))
            {
                return "Phone is already used.";
            }

            _mapper.Map(model, trainer);
            trainer.UpdatedAt = DateTime.Now;
            _trainerRepository.Update(trainer);
            return null;
        }

        public string? Delete(int id)
        {
            var trainer = _trainerRepository.GetById(id);
            if (trainer is null)
            {
                return "Trainer was not found.";
            }

            if (_trainerRepository.HasSessions(id))
            {
                return "Trainers who have any sessions on record can't be deleted.";
            }

            _trainerRepository.Delete(trainer);
            return null;
        }
    }
}

