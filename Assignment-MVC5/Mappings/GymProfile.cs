using Assignment_MVC5.Models;
using Assignment_MVC5.ViewModels.Members;
using Assignment_MVC5.ViewModels.Plans;
using Assignment_MVC5.ViewModels.Trainers;
using AutoMapper;

namespace Assignment_MVC5.Mappings
{
    public class GymProfile : Profile
    {
        public GymProfile()
        {
            CreateMap<Plan, PlanViewModel>();
            CreateMap<Plan, UpdatePlanViewModel>()
                .ForMember(d => d.PlanName, o => o.MapFrom(s => s.Name));

            CreateMap<Member, MemberViewModel>()
                .ForMember(d => d.Gender, o => o.MapFrom(s => s.Gender.ToString()));

            CreateMap<Member, MemberDetailsViewModel>()
                .IncludeBase<Member, MemberViewModel>()
                .ForMember(d => d.DateOfBirth, o => o.MapFrom(s => s.DateOfBirth.ToShortDateString()))
                .ForMember(d => d.Address, o => o.MapFrom(s =>
                    s.Address.BuildingNumber + " - " + s.Address.Street + " - " + s.Address.City))
                .ForMember(d => d.PlanName, o => o.MapFrom(s => CurrentMembership(s) == null ? null : CurrentMembership(s)!.Plan.Name))
                .ForMember(d => d.MembershipStatus, o => o.MapFrom(s => MembershipStatus(s)))
                .ForMember(d => d.MembershipStartDate, o => o.MapFrom(s => CurrentMembership(s) == null ? null : CurrentMembership(s)!.StartDate.ToShortDateString()))
                .ForMember(d => d.MembershipEndDate, o => o.MapFrom(s => CurrentMembership(s) == null ? null : CurrentMembership(s)!.EndDate.ToShortDateString()));

            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(d => d.DateOfBirth, o => o.MapFrom(s => s.DateOfBirth.GetValueOrDefault()))
                .ForMember(d => d.Address, o => o.MapFrom(s => new Address
                {
                    BuildingNumber = s.BuildingNumber.GetValueOrDefault().ToString(),
                    Street = s.Street,
                    City = s.City
                }))
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.Photo, o => o.Ignore())
                .ForMember(d => d.JoinDate, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore())
                .ForMember(d => d.UpdatedAt, o => o.Ignore())
                .ForMember(d => d.Memberships, o => o.Ignore());

            CreateMap<Member, UpdateMemberViewModel>()
                .ForMember(d => d.BuildingNumber, o => o.MapFrom(s => ParseBuilding(s.Address.BuildingNumber)))
                .ForMember(d => d.Street, o => o.MapFrom(s => s.Address.Street))
                .ForMember(d => d.City, o => o.MapFrom(s => s.Address.City));

            CreateMap<UpdateMemberViewModel, Member>()
                .ForMember(d => d.Name, o => o.Ignore())
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.DateOfBirth, o => o.Ignore())
                .ForMember(d => d.Gender, o => o.Ignore())
                .ForMember(d => d.Photo, o => o.Ignore())
                .ForMember(d => d.JoinDate, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore())
                .ForMember(d => d.UpdatedAt, o => o.Ignore())
                .ForMember(d => d.Memberships, o => o.Ignore())
                .ForPath(d => d.Address.BuildingNumber, o => o.MapFrom(s => s.BuildingNumber.ToString()))
                .ForPath(d => d.Address.Street, o => o.MapFrom(s => s.Street))
                .ForPath(d => d.Address.City, o => o.MapFrom(s => s.City));

            CreateMap<Trainer, TrainerViewModel>()
                .ForMember(d => d.Specialties, o => o.MapFrom(s => s.Specialties))
                .ForMember(d => d.Address, o => o.MapFrom(s =>
                    s.Address.BuildingNumber + " - " + s.Address.Street + " - " + s.Address.City))
                .ForMember(d => d.Gender, o => o.MapFrom(s => s.Gender.ToString()))
                .ForMember(d => d.DateOfBirth, o => o.MapFrom(s => s.DateOfBirth.ToShortDateString()))
                .ForMember(d => d.HireDate, o => o.MapFrom(s => s.HireDate));

            CreateMap<CreateTrainerViewModel, Trainer>()
                .ForMember(d => d.Specialties, o => o.MapFrom(s => s.Specialties.GetValueOrDefault().ToString()))
                .ForMember(d => d.DateOfBirth, o => o.MapFrom(s => s.DateOfBirth.GetValueOrDefault()))
                .ForMember(d => d.Address, o => o.MapFrom(s => new Address
                {
                    BuildingNumber = s.BuildingNumber.GetValueOrDefault().ToString(),
                    Street = s.Street,
                    City = s.City
                }))
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.HireDate, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore())
                .ForMember(d => d.UpdatedAt, o => o.Ignore())
                .ForMember(d => d.Sessions, o => o.Ignore());

            CreateMap<Trainer, TrainerToUpdateViewModel>()
                .ForMember(d => d.Specialties, o => o.MapFrom(s => ParseSpecialty(s.Specialties)))
                .ForMember(d => d.BuildingNumber, o => o.MapFrom(s => ParseBuilding(s.Address.BuildingNumber)))
                .ForMember(d => d.Street, o => o.MapFrom(s => s.Address.Street))
                .ForMember(d => d.City, o => o.MapFrom(s => s.Address.City));

            CreateMap<TrainerToUpdateViewModel, Trainer>()
                .ForMember(d => d.Specialties, o => o.MapFrom(s => s.Specialties.GetValueOrDefault().ToString()))
                .ForMember(d => d.Name, o => o.Ignore())
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.DateOfBirth, o => o.Ignore())
                .ForMember(d => d.Gender, o => o.Ignore())
                .ForMember(d => d.HireDate, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore())
                .ForMember(d => d.UpdatedAt, o => o.Ignore())
                .ForMember(d => d.Sessions, o => o.Ignore())
                .ForPath(d => d.Address.BuildingNumber, o => o.MapFrom(s => s.BuildingNumber.ToString()))
                .ForPath(d => d.Address.Street, o => o.MapFrom(s => s.Street))
                .ForPath(d => d.Address.City, o => o.MapFrom(s => s.City));
        }

        private static Membership? CurrentMembership(Member member)
        {
            var now = DateTime.Now;
            return member.Memberships
                .Where(m => m.EndDate > now)
                .OrderBy(m => m.StartDate)
                .FirstOrDefault();
        }

        private static string? MembershipStatus(Member member)
        {
            var membership = CurrentMembership(member);
            if (membership is null)
            {
                return null;
            }

            // Session 04 slide: StartDate <= now ? "Active" : "Upcoming"
            return membership.StartDate <= DateTime.Now ? "Active" : "Upcoming";
        }

        private static int ParseBuilding(string value)
        {
            return int.TryParse(value, out var number) ? number : 0;
        }

        private static string Initials(string name)
        {
            var parts = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            return string.Concat(parts.Take(2).Select(p => char.ToUpperInvariant(p[0])));
        }

        private static Specialties? ParseSpecialty(string? value)
        {
            return Enum.TryParse<Specialties>(value, out var specialty) ? specialty : null;
        }
    }
}
