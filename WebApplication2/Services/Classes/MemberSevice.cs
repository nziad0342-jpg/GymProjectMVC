using AutoMapper;
using AutoMapper.Execution;
using WebApplication2.Entities;
using WebApplication2.Repostries.Interfaces;
using WebApplication2.Services.Interfaces;
using WebApplication2.View_Model.Member;
using Member = WebApplication2.Entities.Member;

namespace WebApplication2.Services.Classes
{
    public class MemberSevice : IMemberService
    {
        private readonly IMemberRepository _memberRepo;
        private readonly IMemberhsipRepository _memberShipRepos;
        private readonly IAttachmentService _attachmentService;
        private readonly IMapper _mapper;
        private const string PhotoFolder = "MemberPictures";

        public MemberSevice(IMemberRepository memberRepo,
                            IMemberhsipRepository memberShipRepos,
                            IAttachmentService attachmentService,
                            IMapper mapper)
        {
            _memberRepo = memberRepo;
            _memberShipRepos = memberShipRepos;
            _attachmentService = attachmentService;
            _mapper = mapper;
        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
           var IsOldEnough = model.DateOfBirth > DateOnly.FromDateTime(DateTime.Now);
            if (IsOldEnough)
                return false;

            var IsPhoneExists = await _memberRepo.AnyAsync(M => M.Phone == model.Phone, ct);
            if (IsPhoneExists)
                return false;
            var IsEmailExists = await _memberRepo.AnyAsync(M => M.Email == model.Email, ct);
            if (IsEmailExists)
                return false;

            await using var photoStream = model.PhotoFile.OpenReadStream();
            var photo = await _attachmentService.UploadAsync(photoStream, model.PhotoFile.FileName,PhotoFolder,ct);
            if (string.IsNullOrEmpty(photo))
                return false;


            var member = _mapper.Map<Member>(model);
            member.Photo = photo;
            var result = await _memberRepo.AddAsync(member, ct);
            if (result == 0)
                _attachmentService.Delete(photo, PhotoFolder);
            return result > 0;
        }

        public async Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepo.FirstOrDefaultAsync(M => M.Id == id, true, ct);
            if (member is null)
                return false;
            var hasCurrentMemberships = await _memberShipRepos.AnyAsync(Mb => Mb.MemberId == id && Mb.EndDate > DateTime.Now, ct);
            if (hasCurrentMemberships)
                return false;
            var result =  await _memberRepo.DeleteAsync(member, ct) > 0;
            if (result)
                _attachmentService.Delete(member.Photo, PhotoFolder);
            return result;

        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default)
        {
            var members = await _memberRepo.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<Member>, IEnumerable<MemberViewModel>>(members);
            /*   return members.Select(M => new MemberViewModel()
            {
                Id = M.Id,
                Name = M.Name,
                Email = M.Email,
                Phone = M.Phone,
                Gender = M.Gender.ToString()
            });
         */
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepo.GetMemberWithMembershipAsync(id, ct);
            if (member is null)
                return null;
            return _mapper.Map<MemberDetailsViewModel>(member);
          /*  return new MemberDetailsViewModel()
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString(),
                DateOfBirth = member.DateOfBirth.ToString(),
                Address = $"{member.Address.BuildingNumber} - {member.Address.City} - {member.Address.Country}",
                PlanName = member.MemberShips.FirstOrDefault()?.Plan.Name,
                MembershipStatus = member.MemberShips.FirstOrDefault()?.Status,
                MembershipStartDate = member.MemberShips.FirstOrDefault()?.StartDate.ToString(),
                MembershipEndDate = member.MemberShips.FirstOrDefault()?.EndDate.ToString()
            };
          */
        }

        public async Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepo.FirstOrDefaultAsync(M => M.Id == id, false, ct);
            return member is null ? null : _mapper.Map<UpdateMemberViewModel>(member);
        }

        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel model, CancellationToken ct = default)
        {
           var member = await _memberRepo.FirstOrDefaultAsync(M => M.Id == id, true, ct);
            if (member is null)
                return false;

            var IsPhoneExists = await _memberRepo.AnyAsync(M => M.Phone == model.Phone &&M.Id!=id, ct);
            if (IsPhoneExists)
                return false;
            var IsEmailExists = await _memberRepo.AnyAsync(M => M.Email == model.Email && M.Id != id, ct);
            if (IsEmailExists)
                return false;

            _mapper.Map<UpdateMemberViewModel, Member>(model, member);
            var result = await _memberRepo.UpdateAsync(ct);
            return result > 0;
        }

        public async Task<string?> GetMemberPhotoAsync(int id, CancellationToken ct = default)
        {
            return await _memberRepo.GetPhotoAsync(id, ct);
        }
    }
}
