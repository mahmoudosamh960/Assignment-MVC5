using Assignment_MVC5.Repositories;
using Assignment_MVC5.ViewModels.Members;
using AutoMapper;

namespace Assignment_MVC5.Services
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;
        private readonly IAttachmentService _attachmentService;

        public MemberService(IMemberRepository memberRepository, IMapper mapper, IAttachmentService attachmentService)
        {
            _memberRepository = memberRepository;
            _mapper = mapper;
            _attachmentService = attachmentService;
        }

        public string? GetPhotoName(int id)
        {
            return _memberRepository.GetById(id)?.Photo;
        }

        public IEnumerable<MemberViewModel> GetAll()
        {
            return _mapper.Map<IEnumerable<MemberViewModel>>(_memberRepository.GetAll());
        }

        public MemberDetailsViewModel? GetMemberDetails(int id)
        {
            var member = _memberRepository.GetById(id);
            return member is null ? null : _mapper.Map<MemberDetailsViewModel>(member);
        }

        public UpdateMemberViewModel? GetForEdit(int id)
        {
            var member = _memberRepository.GetById(id);
            return member is null ? null : _mapper.Map<UpdateMemberViewModel>(member);
        }

        public async Task<string?> CreateAsync(CreateMemberViewModel model)
        {
            if (_memberRepository.EmailExists(model.Email))
            {
                return "Email is already used.";
            }

            if (_memberRepository.PhoneExists(model.Phone))
            {
                return "Phone is already used.";
            }

            var member = _mapper.Map<Models.Member>(model);
            member.CreatedAt = DateTime.Now;
            member.UpdatedAt = DateTime.Now;

            if (model.PhotoFile is not null)
            {
                await using var stream = model.PhotoFile.OpenReadStream();
                var stored = await _attachmentService.UploadAsync(stream, model.PhotoFile.FileName, "members");
                if (stored is null)
                {
                    return "Photo must be a JPG or PNG up to 5 MB.";
                }

                member.Photo = stored;
            }

            _memberRepository.Add(member);
            return null;
        }

        public string? Update(int id, UpdateMemberViewModel model)
        {
            var member = _memberRepository.GetById(id);
            if (member is null)
            {
                return "Member was not found.";
            }

            if (_memberRepository.EmailExists(model.Email, id))
            {
                return "Email is already used.";
            }

            if (_memberRepository.PhoneExists(model.Phone, id))
            {
                return "Phone is already used.";
            }

            _mapper.Map(model, member);
            member.UpdatedAt = DateTime.Now;
            _memberRepository.Update(member);
            return null;
        }

        public string? Delete(int id)
        {
            var member = _memberRepository.GetById(id);
            if (member is null)
            {
                return "Member was not found.";
            }

            // Session 04: Member with an active membership can't be removed
            if (member.Memberships.Any(m => m.EndDate > DateTime.Now))
            {
                return "Cancel the membership first, or the delete will be refused.";
            }

            if (member.Memberships.Any())
            {
                return "This member still has membership history and can't be deleted.";
            }

            if (!string.IsNullOrWhiteSpace(member.Photo))
            {
                _attachmentService.Delete(member.Photo, "members");
            }

            _memberRepository.Delete(member);
            return null;
        }
    }
}
