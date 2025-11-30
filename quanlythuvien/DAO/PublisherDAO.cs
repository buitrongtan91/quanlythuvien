// File: DAO/PublisherDAO.cs
using DAO;
using Microsoft.EntityFrameworkCore;
using quanlythuvien.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace quanlythuvien.DAO
{
    public class PublisherDAO
    {
        private readonly AppDbContext _context;

        public PublisherDAO(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Publisher>> GetAllAsync()
        {
            return await _context.Publishers
                .AsNoTracking()
                .OrderBy(p => p.Name)
                .ToListAsync();
        }

        public async Task<Publisher?> GetByIdAsync(int id)
        {
            return await _context.Publishers
                .FirstOrDefaultAsync(p => p.PublisherId == id);
        }

        public void Add(Publisher publisher)
        {
            _context.Publishers.Add(publisher);
        }

        public void Update(Publisher publisher)
        {
            _context.Publishers.Update(publisher);
        }

        public void Delete(Publisher publisher)
        {
            _context.Publishers.Remove(publisher);
        }

        public async Task<bool> IsNameExistsAsync(string name, int? excludeId = null)
        {
            return await _context.Publishers
                .AnyAsync(p => p.Name.Trim().ToLower() == name.Trim().ToLower()
                            && (excludeId == null || p.PublisherId != excludeId));
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}