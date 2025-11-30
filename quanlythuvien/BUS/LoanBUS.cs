// LoanBUS.cs – KHÔNG DÙNG ReturnDate, CHỈ DÙNG Status
using quanlythuvien.DAO;
using quanlythuvien.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace quanlythuvien.BUS
{
    public class LoanBUS
    {
        private readonly LoanDAO _loanDAO;
        private readonly BookDAO _bookDAO;

        public LoanBUS(LoanDAO loanDAO, BookDAO bookDAO)
        {
            _loanDAO = loanDAO;
            _bookDAO = bookDAO;
        }

        #region TẠO PHIẾU MƯỢN
        /// <summary>
        /// Tạo phiếu mượn mới
        /// </summary>
        public async Task<Loan> CreateBorrowAsync(
            int memberId,
            List<int> bookIds,
            DateTime borrowDate,
            DateTime dueDate)
        {
            // Validate
            if (bookIds == null || !bookIds.Any())
                throw new ArgumentException("Chưa chọn sách để mượn!");

            if (bookIds.Count > 5)
                throw new InvalidOperationException("Chỉ được mượn tối đa 5 cuốn!");

            var distinctBookIds = bookIds.Distinct().ToList();

            // Kiểm tra từng cuốn sách
            foreach (var bookId in distinctBookIds)
            {
                var book = await _bookDAO.GetByIdAsync(bookId);

                if (book == null)
                    throw new KeyNotFoundException($"Không tìm thấy sách ID: {bookId}");

                if (book.AvailableCopies <= 0)
                    throw new InvalidOperationException($"Sách '{book.Title}' đã hết!");
            }

            // Tạo đối tượng Loan
            var loan = new Loan
            {
                MemberId = memberId,
                LoanDate = borrowDate,
                DueDate = dueDate,
                Status = "Đang mượn",
                LoanDetails = distinctBookIds.Select(id => new LoanDetail
                {
                    BookId = id
                }).ToList()
            };

            // Lưu vào database
            return await _loanDAO.CreateLoanAsync(loan, distinctBookIds);
        }
        #endregion

        #region LẤY DANH SÁCH PHIẾU MƯỢN
        /// <summary>
        /// Lấy tất cả phiếu mượn (có thể lọc theo trạng thái)
        /// </summary>
        public async Task<List<Loan>> GetAllLoansAsync(string? statusFilter = null)
        {
            // Tự động cập nhật trạng thái quá hạn trước
            await _loanDAO.AutoUpdateOverdueStatusAsync();

            // Lấy danh sách
            return await _loanDAO.GetAllAsync(statusFilter);
        }

        /// <summary>
        /// Lấy phiếu mượn theo ID
        /// </summary>
        public async Task<Loan?> GetLoanByIdAsync(int loanId)
        {
            return await _loanDAO.GetByIdAsync(loanId);
        }

        /// <summary>
        /// Lấy phiếu mượn theo Member ID
        /// </summary>
        public async Task<List<Loan>> GetLoansByMemberIdAsync(int memberId)
        {
            var allLoans = await _loanDAO.GetAllAsync();
            return allLoans.Where(l => l.MemberId == memberId).ToList();
        }

        /// <summary>
        /// Lấy các phiếu đang mượn (chưa trả)
        /// </summary>
        public async Task<List<Loan>> GetActiveLoansAsync()
        {
            return await _loanDAO.GetActiveLoansAsync();
        }

        /// <summary>
        /// Lấy các phiếu quá hạn
        /// </summary>
        public async Task<List<Loan>> GetOverdueLoansAsync()
        {
            return await _loanDAO.GetOverdueLoansAsync();
        }
        #endregion

        #region TRẢ SÁCH
        /// <summary>
        /// Trả sách (cập nhật Status = "Đã trả")
        /// </summary>
        public async Task<bool> ReturnBooksAsync(int loanId)
        {
            var loan = await _loanDAO.GetByIdAsync(loanId);
            if (loan == null)
                throw new KeyNotFoundException("Không tìm thấy phiếu mượn!");

            if (loan.Status == "Đã trả")
                throw new InvalidOperationException("Phiếu mượn này đã được trả!");

            // Sử dụng phương thức ReturnBooksAsync của DAO (có transaction)
            return await _loanDAO.ReturnBooksAsync(loanId);
        }
        #endregion

        #region CẬP NHẬT TRẠNG THÁI
        /// <summary>
        /// Cập nhật trạng thái phiếu mượn
        /// </summary>
        public async Task<bool> UpdateLoanStatusAsync(int loanId, string newStatus)
        {
            return await _loanDAO.UpdateStatusAsync(loanId, newStatus);
        }
        #endregion

        #region XÓA PHIẾU MƯỢN
        /// <summary>
        /// Xóa/Hủy phiếu mượn (chỉ khi cần thiết)
        /// </summary>
        public async Task<bool> DeleteLoanAsync(int loanId)
        {
            var loan = await _loanDAO.GetByIdAsync(loanId);
            if (loan == null)
                throw new KeyNotFoundException("Không tìm thấy phiếu mượn!");

            return await _loanDAO.DeleteAsync(loanId);
        }
        #endregion

        #region THỐNG KÊ
        /// <summary>
        /// Đếm số phiếu mượn theo trạng thái
        /// </summary>
        public async Task<Dictionary<string, int>> GetLoanStatisticsAsync()
        {
            return await _loanDAO.GetStatisticsAsync();
        }

        /// <summary>
        /// Đếm tổng số sách đang được mượn
        /// </summary>
        public async Task<int> CountBorrowedBooksAsync()
        {
            return await _loanDAO.CountBorrowedBooksAsync();
        }
        #endregion
    }
}