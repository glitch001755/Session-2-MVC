using AutoMapper;
using GymManagment.Entites;
using GymManagment.Repositories.Interfaces;
using GymManagment.Services.Interfaces;
using GymManagment.ViewModels.Members;

namespace GymManagment.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;
        private readonly IMembershipRepository _membershipRepository;
        private readonly IAttachmentService _attachmentService;
        public MemberService(IMemberRepository memberRepository, IMapper mapper, IMembershipRepository membershipRepository, IAttachmentService attachmentService)
        {
            _memberRepository = memberRepository;
            _mapper = mapper;
            _membershipRepository = membershipRepository;
            _attachmentService = attachmentService;
        }

        private const string PhotosFolder = "MembersPictures";
        public async Task<bool> CreateMemberAsync(MemberCreateViewModel model, CancellationToken ct = default)
        {
            var isOldEnough = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.UtcNow).AddYears(-16);
            if (!isOldEnough)
                return false;

            if (await _memberRepository.AnyAsync(m => m.Email == model.Email, ct))
                return false;

            if (await _memberRepository.AnyAsync(m => m.Phone == model.Phone, ct))
                return false;


            await using var photoStream = model.PhotoFile.OpenReadStream();

            var photo = await _attachmentService.UploadAsync(photoStream, model.PhotoFile.FileName, PhotosFolder, ct);
            if (string.IsNullOrEmpty(photo))
                return false;

            var member = _mapper.Map<Member>(model);
            member.Photo = photo;

            var result = await _memberRepository.AddAsync(member, ct) > 0;

            if (!result) //adding to db failed [rollback --> delete the uploaded img]
                _attachmentService.Delete(photo, PhotosFolder);

            return result;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<Member>, IEnumerable<MemberViewModel>>(members);
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int memberId, CancellationToken ct = default)
        {
            var now = DateTime.Now;
            var member = await _memberRepository.GetMemberWithCurrentOrUpcomingMembershipAsync(memberId, now, ct);
            if (member is null)
                return null;

            var viewModel = _mapper.Map<MemberDetailsViewModel>(member);
            var membership = member.MemberSubscriptions.FirstOrDefault();
            if (membership is not null)
            {
                viewModel.MembershipStatus = membership.StartDate <= now ? "Active" : "Upcoming";
            }

            return viewModel;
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

            if (result && member.Photo is not null)
            {
                _attachmentService.Delete(member.Photo, PhotosFolder);
            }

            return result;
        }

        public async Task<bool> UpdateMemberDetailsAsync(int id, UpdateMemberViewModel model, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == id, tracking: true, ct: ct);
            if (member is null) return false;

            if (await _memberRepository.AnyAsync(m => m.Email == model.Email && m.Id != id, ct))
                return false;

            if (await _memberRepository.AnyAsync(m => m.Phone == model.Phone && m.Id != id, ct))
                return false;

            _mapper.Map<UpdateMemberViewModel, Member>(model, member);
            return await _memberRepository.UpdateAsync(ct) > 0;
        }

        public Task<string?> GetMemberPhotoAsync(int memberId, CancellationToken ct = default)
        {
            return _memberRepository.GetPhotoAsync(memberId, ct);
        }
    }
}