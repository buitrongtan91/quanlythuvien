// File: DAO/CategoryDAO.cs
using DAO;
using Microsoft.EntityFrameworkCore;
using quanlythuvien.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace quanlythuvien.DAO
{
    public class CategoryDAO
    {
        private readonly AppDbContext _context;

        public CategoryDAO(AppDbContext context)
        {
            _context = context;
        }

        // Lấy tất cả thể loại
        public async Task<List<Category>> GetAllAsync()
        {
            return await _context.Categories
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

        // Lấy theo ID
        public async Task<Category?> GetByIdAsync(int id)
        {
            return await _context.Categories
                .FirstOrDefaultAsync(c => c.CategoryId == id);
        }

        // Thêm mới
        public void Add(Category category)
        {
            _context.Categories.Add(category);
        }

        // Cập nhật
        public void Update(Category category)
        {
            _context.Categories.Update(category);
        }

        // Xóa
        public void Delete(Category category)
        {
            _context.Categories.Remove(category);
        }

        // Kiểm tra tên thể loại đã tồn tại chưa (tránh trùng)
        public async Task<bool> IsNameExistsAsync(string name, int? excludeId = null)
        {
            return await _context.Categories
                .AnyAsync(c => c.Name.Trim().ToLower() == name.Trim().ToLower()
                            && (excludeId == null || c.CategoryId != excludeId));
        }

        // Lưu thay đổi (gọi chung)
        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}