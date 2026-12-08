using GymSystem_01.Repositories.Interfaces;
using GymSystem_01.Services.Interfaces;
using GymSystem_01.ViewModel.Member;

namespace GymSystem_01.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository memberRepo;

        public MemberService(IMemberRepository memberRepo)
        {
            this.memberRepo = memberRepo;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await memberRepo.GetAllAsync(ct);

            var memberVM = members.Select(M => new MemberViewModel
            {
                Id = M.Id,
                Name = M.Name,
                Email = M.Email,
                Phone = M.Phone,
                Gender = M.Gender.ToString()
            });

            return memberVM;
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
            var member = await memberRepo.GetMemberByIdAsync(id, ct);
            if(member is null) return null;

            var memberVM = new MemberDetailsViewModel
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString(),
                DateOfBirty = member.DateOfBirty.ToString(),
                Address = $"{member.Address.BuildingNumber}-{member.Address.street}-{member.Address.Country}"
            };
            return memberVM;
        }
    }
}
