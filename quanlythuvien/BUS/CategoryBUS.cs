using quanlythuvien.DAO;
using quanlythuvien.Entities;

namespace quanlythuvien.BUS
{
    public class CategoryBUS
    {
        private readonly CategoryDAO _categoryDAO;
        public CategoryBUS(CategoryDAO categoryDAO)
        {
            _categoryDAO = categoryDAO;
        }

        public async Task<List<Category>> ListAllCategoriesCAsync()
        {
            return await _categoryDAO.GetAllAsync();
        }
    }
}