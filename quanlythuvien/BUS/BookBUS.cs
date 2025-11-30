using quanlythuvien.DAO;
using quanlythuvien.DTO;
using quanlythuvien.Entities;

namespace quanlythuvien.BUS
{
    public class BookBUS
    {
        private readonly BookDAO _bookDAO;

        public BookBUS(BookDAO bookDAO)
        {
            _bookDAO = bookDAO;
        }
        public async Task<List<Book>> ListAllBooksAsync()
        {
            return await _bookDAO.GetAllAsync();
        }

        public async Task<Book?> GetBookByIdAsync(int bookId)
        {
            return await _bookDAO.GetByIdAsync(bookId);
        }

        public async Task<bool> AddBookAsync(BookCreateUpdateDTO dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));

            var book = new Book
            {
                Title = dto.Title.Trim(),
                Description = dto.Description,
                PublicationYear = dto.PublicationYear,
                Language = dto.Language,
                TotalCopies = 0,
                AvailableCopies = 0,
                PublisherId = dto.PublisherId,
                CategoryId = dto.CategoryId,
                AuthorId = dto.AuthorId
            };

            _bookDAO.AddBook(book);
            await _bookDAO.SaveChangesAsync();
            return true;
        }

        // 4. Cập nhật sách
        public async Task<bool> UpdateBookAsync(int bookId, BookCreateUpdateDTO dto)
        {
            var book = await _bookDAO.GetByIdAsync(bookId);
            if (book == null)
                throw new KeyNotFoundException("Không tìm thấy sách.");

            // CHỈ CẬP NHẬT NHỮNG TRƯỜNG ĐƯỢC PHÉP
            book.Title = dto.Title.Trim();
            book.Description = dto.Description;
            book.PublicationYear = dto.PublicationYear;
            book.Language = dto.Language;
            book.PublisherId = dto.PublisherId;
            book.CategoryId = dto.CategoryId;
            book.AuthorId = dto.AuthorId;
            book.CoverImage = dto.CoverImage;

            // KHÔNG CHO PHÉP THAY ĐỔI TotalCopies và AvailableCopies ở đây
            // (Nếu muốn thay đổi số lượng → làm form riêng "Quản lý nhập kho")

            _bookDAO.UpdateBook(book);
            await _bookDAO.SaveChangesAsync();
            return true;
        }
    }
}