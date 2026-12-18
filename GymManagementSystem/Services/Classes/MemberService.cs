using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Members;

namespace GymManagementSystem.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMembershipRepository _membershipRepository;
        private readonly IMapper _mapper;
        private readonly IAttachmentService _attachmentService;

        public MemberService(
            IMemberRepository memberRepository,

            IMembershipRepository membershipRepository,
            IMapper mapper,
            IAttachmentService attachmentService
            )
        {
            this._memberRepository = memberRepository;
            this._membershipRepository = membershipRepository;
            this._mapper = mapper;
            this._attachmentService = attachmentService;
        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel createMember, CancellationToken ct = default)
        {
            if (await _memberRepository.AnyAsync(m => m.Email == createMember.Email)) return false;
            if (await _memberRepository.AnyAsync(m => m.Phone == createMember.Phone)) return false;

            using var stream = createMember.PhotoFile.OpenReadStream();

            var photo = await _attachmentService.UploadAsync(stream, createMember.PhotoFile.FileName, "MembersPictures", ct);

            var member = _mapper.Map<Member>(createMember);
            member.Photo = photo;
            var result = await _memberRepository.AddAsync(member)>0;
            if(result == false) 
            {
                _attachmentService.Delete(member.Photo, "MembersPictures");
            }
            return result;
        }

        public async Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(m=>m.Id==id,true,ct);
            if (member == null) return false;

            var flag = await _membershipRepository.AnyAsync(m => m.Id == id && m.EndDate > DateTime.Now,ct);
            if (flag) return false;

            var result = await _memberRepository.DeleteAsync(member, ct) > 0;
            if(result && member.Photo is not null) 
            {
                _attachmentService.Delete(member.Photo, "MembersPictures");
            }
            return result;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllAsync(ct);


            //var memberViewModels = members.Select(M => new MemberViewModel()
            //{
            //    Id = M.Id,
            //    Name = M.Name,
            //    Email = M.Email,
            //    Phone = M.Phone,
            //    Gender = M.Gender.ToString()
            //});

            var memberViewModels = _mapper.Map<IEnumerable<MemberViewModel>>(members);
            return memberViewModels;
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetMemberWithCurrentOrUpcomingMembershipAsync(id, DateTime.Now, ct);
            if (member == null) return null;
            //var memberViewModel = new MemberDetailsViewModel()
            //{
            //    Id = member.Id,
            //    Name = member.Name,
            //    Email = member.Email,
            //    Phone = member.Phone,
            //    Gender = member.Gender.ToString(),
            //    DateOfBirth = member.DateOfBirth.ToString(),
            //    Address = $" {member.Address.BuildingNumber} - {member.Address.Street} - {member.Address.City}"
            //};
            var memberViewModel = _mapper.Map<MemberDetailsViewModel>(member);
            return memberViewModel;
        }

        public async Task<string?> GetMemberPhotoAsync(int memberId, CancellationToken ct = default)
        {
            return await _memberRepository.GetPhotoAsync(memberId,ct);
        }

        public async Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(m=>m.Id==id,ct:ct);
            if (member is null) return null;

            var memberViewModel = new UpdateMemberViewModel()
            {
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                BuildingNumber = member.Address.BuildingNumber,
                Street = member.Address.Street,
                City = member.Address.City
            };
            return memberViewModel;
        }

        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel updateMember, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == id, true, ct);
            if (member == null) return false;
            if (await _memberRepository.AnyAsync(m => m.Email == updateMember.Email && m.Id != id, ct)) return false;
            if (await _memberRepository.AnyAsync(m => m.Phone == updateMember.Phone && m.Id != id, ct)) return false;


            _mapper.Map(updateMember, member);

            return await _memberRepository.UpdateAsync(ct)>0;
        }
    }
}
