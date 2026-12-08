using GymSystem_01.Context;
using GymSystem_01.Entities;
using GymSystem_01.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymSystem_01.Repositories.Classes
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext dbContext;

        public MemberRepository(GymDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default)
        {
            return await dbContext.Members.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Member?> GetMemberByIdAsync(int id, CancellationToken ct = default)
        {
            return await dbContext.Members.AsNoTracking().FirstAsync(m => m.Id == id, ct);
        }
    }
}
