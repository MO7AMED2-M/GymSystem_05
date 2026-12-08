using GymSystem_01.Entities;

namespace GymSystem_01.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default);
        Task<Member?> GetMemberByIdAsync(int id, CancellationToken ct = default);
    }
}
