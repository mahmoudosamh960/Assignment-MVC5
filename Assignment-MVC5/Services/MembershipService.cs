using Assignment_MVC5.Models;
using Assignment_MVC5.Repositories;
using Assignment_MVC5.ViewModels.Memberships;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Assignment_MVC5.Services
{
    public class MembershipService : IMembershipService
    {
        private readonly IMembershipRepository _membershipRepository;
        private readonly IMemberRepository _memberRepository;
        private readonly IPlanRepository _planRepository;

        public MembershipService(
            IMembershipRepository membershipRepository,
            IMemberRepository memberRepository,
            IPlanRepository planRepository)
        {
            _membershipRepository = membershipRepository;
            _memberRepository = memberRepository;
            _planRepository = planRepository;
        }

        public IEnumerable<MembershipViewModel> GetAll()
        {
            var now = DateTime.Now;
            return _membershipRepository.GetAllWithMemberAndPlan().Select(m => new MembershipViewModel
            {
                Id = m.Id,
                MemberId = m.MemberId,
                MemberName = m.Member.Name,
                PlanName = m.Plan.Name,
                StartDate = m.StartDate,
                EndDate = m.EndDate,
                RemainingDays = m.EndDate > now ? (int)Math.Ceiling((m.EndDate - now).TotalDays) : 0,
                Status = m.EndDate <= now ? "Expired" : m.StartDate > now ? "Upcoming" : "Active"
            });
        }

        public SelectList GetMembersWithoutCurrentMembership(int? selectedId = null)
        {
            var busyIds = _membershipRepository.GetAll()
                .Where(m => m.EndDate > DateTime.Now)
                .Select(m => m.MemberId)
                .ToHashSet();

            var members = _memberRepository.GetAll()
                .Where(m => !busyIds.Contains(m.Id) || m.Id == selectedId)
                .Select(m => new { m.Id, m.Name });

            return new SelectList(members, "Id", "Name", selectedId);
        }

        public SelectList GetActivePlans()
        {
            var plans = _planRepository.GetAll().Where(p => p.IsActive).Select(p => new { p.Id, p.Name });
            return new SelectList(plans, "Id", "Name");
        }

        public string? Create(CreateMemberShipViewModel model)
        {
            var member = _memberRepository.GetById(model.MemberId);
            if (member is null)
            {
                return "Member was not found.";
            }

            var plan = _planRepository.GetById(model.PlanId);
            if (plan is null || !plan.IsActive)
            {
                return "Only active plans can be assigned.";
            }

            var start = model.StartDate?.Date ?? DateTime.Today;
            if (start < DateTime.Today)
            {
                return "Start date can't be in the past.";
            }

            var current = _membershipRepository.GetCurrentByMemberId(model.MemberId);
            if (current is not null)
            {
                // Session 05: queue, don't overlap. New membership starts when the latest one ends.
                start = current.EndDate;
            }

            _membershipRepository.Add(new Membership
            {
                MemberId = member.Id,
                PlanId = plan.Id,
                StartDate = start,
                EndDate = start.AddDays(plan.DurationDays),
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            });

            return null;
        }

        public string? Cancel(int memberId)
        {
            var membership = _membershipRepository.GetCurrentByMemberId(memberId);
            if (membership is null)
            {
                return "Nothing to cancel.";
            }

            if (membership.StartDate > DateTime.Now)
            {
                _membershipRepository.Delete(membership);
                return null;
            }

            membership.EndDate = DateTime.Now;
            membership.UpdatedAt = DateTime.Now;
            _membershipRepository.Update(membership);
            return null;
        }
    }
}
