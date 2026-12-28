using Assignment_MVC5.Repositories;
using Assignment_MVC5.ViewModels.Plans;
using AutoMapper;

namespace Assignment_MVC5.Services
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMapper _mapper;

        public PlanService(IPlanRepository planRepository, IMapper mapper)
        {
            _planRepository = planRepository;
            _mapper = mapper;
        }

        public IEnumerable<PlanViewModel> GetAll()
        {
            return _mapper.Map<IEnumerable<PlanViewModel>>(_planRepository.GetAll());
        }

        public UpdatePlanViewModel? GetForEdit(int id)
        {
            var plan = _planRepository.GetById(id);
            if (plan is null)
            {
                return null;
            }

            if (!plan.IsActive || _planRepository.HasActiveOrUpcomingMemberships(id))
            {
                return null;
            }

            return _mapper.Map<UpdatePlanViewModel>(plan);
        }

        public bool? Update(int id, UpdatePlanViewModel model)
        {
            var plan = _planRepository.GetById(id);
            if (plan is null)
            {
                return null;
            }

            if (!plan.IsActive || _planRepository.HasActiveOrUpcomingMemberships(id))
            {
                return false;
            }

            plan.Description = model.Description;
            plan.DurationDays = model.DurationDays;
            plan.Price = model.Price;
            plan.UpdatedAt = DateTime.Now;
            _planRepository.Update(plan);
            return true;
        }

        public string? ToggleStatus(int id)
        {
            var plan = _planRepository.GetById(id);
            if (plan is null)
            {
                return "Plan was not found.";
            }

            if (plan.IsActive && _planRepository.HasActiveOrUpcomingMemberships(id))
            {
                return "A plan with active or upcoming memberships is locked.";
            }

            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;
            _planRepository.Update(plan);
            return null;
        }
    }
}

