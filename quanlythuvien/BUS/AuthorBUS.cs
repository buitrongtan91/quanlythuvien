using quanlythuvien.DAO;
using quanlythuvien.Entities;

namespace quanlythuvien.BUS
{
    public class AuthorBUS
    {
        private readonly AuthorDAO _authorDAO;
        public AuthorBUS(AuthorDAO authorDAO)
        {
            _authorDAO = authorDAO;
        }

        public async Task<List<Author>> ListAllAuthorsAsync()
        {
            return await _authorDAO.GetAllAsync();
        }


    }
}