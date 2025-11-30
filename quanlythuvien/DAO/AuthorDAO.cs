// File: DAO/AuthorDAO.cs
using DAO;
using Microsoft.EntityFrameworkCore;
using quanlythuvien.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace quanlythuvien.DAO
{
    public class AuthorDAO
    {
        private readonly AppDbContext _context;

        public AuthorDAO(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Author>> GetAllAsync()
        {
            return await _context.Authors
                .AsNoTracking()
                .OrderBy(a => a.Name)
                .ToListAsync();
        }

        public async Task<Author?> GetByIdAsync(int id)
        {
            return await _context.Authors
                .FirstOrDefaultAsync(a => a.AuthorId == id);
        }

        public void Add(Author author)
        {
            _context.Authors.Add(author);
        }

        public void Update(Author author)
        {
            _context.Authors.Update(author);
        }

        public void Delete(Author author)
        {
            _context.Authors.Remove(author);
        }

        public async Task<bool> IsNameExistsAsync(string name, int? excludeId = null)
        {
            return await _context.Authors
                .AnyAsync(a => a.Name.Trim().ToLower() == name.Trim().ToLower()
                            && (excludeId == null || a.AuthorId != excludeId));
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}