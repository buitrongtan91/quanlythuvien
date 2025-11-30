using DAO;
using Microsoft.EntityFrameworkCore;
using quanlythuvien.Entities;

namespace quanlythuvien.DAO
{
    public class BookDAO
    {
        private readonly AppDbContext _context;
        public BookDAO(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Book>> GetAllAsync()
        {
            return await _context.Books.Include(b => b.Author).Include(b => b.Publisher).Include(b => b.Category).ToListAsync();
        }

        public async Task<Book?> GetByIdAsync(int bookId)
        {
            return await _context.Books
                .Include(b => b.Author)
                .Include(b => b.Publisher)
                .Include(b => b.Category)
                .FirstOrDefaultAsync(b => b.BookId == bookId);
        }

        public void AddBook(Book book)
        {
            if (book == null) throw new ArgumentNullException(nameof(book));
            _context.Books.Add(book);
        }

        // CẬP NHẬT SÁCH – ĐÂY LÀ METHOD BẠN CẦN
        public void UpdateBook(Book book)
        {
            if (book == null) throw new ArgumentNullException(nameof(book));
            _context.Books.Update(book);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}