using DAO;
using Microsoft.EntityFrameworkCore;
using quanlythuvien.Entities;

namespace quanlythuvien.DAO
{
    public class MemberDAO
    {
        private readonly AppDbContext _context;

        public MemberDAO(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Member>> GetAllAsync()
        {
            return await _context.Members.AsNoTracking().OrderBy(m => m.Name).ToListAsync();
        }
    }
}