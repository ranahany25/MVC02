using AutoMapper;
using MVC02.Entities;
using MVC02.Repositories.Interfaces;
using MVC02.Services.Interfaces;
using MVC02.ViewModels.Members;

namespace MVC02.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IAttachmentService _attachmentService;
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;
        private readonly IMembershipRepository _membershipRepository;
        private const string PhotosFolder = "MembersPictures";

        public MemberService(IAttachmentService attachmentService,IMemberRepository memberRepository,IMapper mapper,IMembershipRepository membershipRepository)
        {
            _attachmentService = attachmentService;
            _memberRepository = memberRepository;
            _mapper = mapper;
            _membershipRepository = membershipRepository;
        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            var IsOldEnough = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-16));
            if (!IsOldEnough) return false;
            if (await _memberRepository.AnyAsync(m => m.Email == model.Email, ct)) return false;
            if (await _memberRepository.AnyAsync(m => m.Phone == model.Phone, ct)) return false;

            await using var PhotoStream = model.PhotoFile.OpenReadStream();
            var Photo = await _attachmentService.UploadAsync(PhotoStream ,model.PhotoFile.FileName,PhotosFolder,ct);
            if (string.IsNullOrEmpty(Photo)) return false;
            var member = _mapper.Map<Member>(model);
            member.Photo= Photo;

            var result = await _memberRepository.AddAsync(member, ct);
            if (result == 0)
            {
                _attachmentService.Delete(Photo, PhotosFolder);
                return false;
            }
            return true;

        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default)
        {
            var Members = await _memberRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<Member>, IEnumerable<MemberViewModel>>(Members);
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int memberId, CancellationToken ct = default)
        {
            var now = DateTime.UtcNow;
            var member = await _memberRepository.GetMemberWithCurrentOrUpComingMembershipAsync(memberId, now, ct);
            if (member is null) return null;

            var viewmodel = _mapper.Map<MemberDetailsViewModel>(member);
            var membership = member.MemberSubscriptions.FirstOrDefault();
            if (membership is not null)
            {
                viewmodel.MembershipStatus = membership.StartDate <= now ? "Active" : "Upcoming";
            }

            return viewmodel;
        }

        public async Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int memberId, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == memberId, ct: ct);
            return member is null ? null : _mapper.Map<UpdateMemberViewModel>(member);
        }

        public async Task<bool> RemoveMemberAsync(int memberId, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == memberId, tracking: true, ct: ct);
            if (member is null) return false;
            var now = DateTime.Now;
            if (await _membershipRepository.AnyAsync(m => m.MemberId == memberId && m.EndDate > now, ct))
                return false;

            var result = await _memberRepository.DeleteAsync(member, ct) > 0;
            if (result)
                _attachmentService.Delete(member.Photo, PhotosFolder);
            return result;
        }

        public async Task<bool> UpdateMemberDetailAsync(int id, UpdateMemberViewModel model, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == id, tracking: true, ct: ct);
            if (member is null) return false;
            if (await _memberRepository.AnyAsync(m => m.Email == model.Email &&m.Id!=id, ct)) return false;
            if (await _memberRepository.AnyAsync(m => m.Phone == model.Phone && m.Id != id, ct)) return false;
            _mapper.Map(model, member);
            return await _memberRepository.UpdateAsync(ct) > 0;
        }

        public async Task<string?> GetMemberPhotoAsync(int memberId, CancellationToken ct = default)
        {
            return await _memberRepository.GetPhotoAsync(memberId, ct);
        }
    }
}
