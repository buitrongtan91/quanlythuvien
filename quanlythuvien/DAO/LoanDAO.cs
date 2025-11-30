// LoanDAO.cs - KHÔNG DÙNG ReturnDate, CHỈ DÙNG Status
using DAO;
using Microsoft.EntityFrameworkCore;
using quanlythuvien.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace quanlythuvien.DAO
{
    public class LoanDAO
    {
        private readonly AppDbContext _context;

        public LoanDAO(AppDbContext context)
        {
            _context = context;
        }

        #region READ - LẤY DỮ LIỆU
        /// <summary>
        /// Lấy tất cả phiếu mượn (có thể lọc theo trạng thái)
        /// </summary>
        public async Task<List<Loan>> GetAllAsync(string? status = null)
        {
            var query = _context.Loans
                .Include(l => l.Member)
                .Include(l => l.LoanDetails!)
                    .ThenInclude(ld => ld.Book!)
                        .ThenInclude(b => b.Author)
                .Include(l => l.LoanDetails!)
                    .ThenInclude(ld => ld.Book!)
                        .ThenInclude(b => b.Category)
                .AsQueryable();

            if (!string.IsNullOrEmpty(status))
                query = query.Where(l => l.Status == status);

            return await query
                .OrderByDescending(l => l.LoanDate)
                .ToListAsync();
        }

        /// <summary>
        /// Lấy phiếu mượn theo ID
        /// </summary>
        public async Task<Loan?> GetByIdAsync(int loanId)
        {
            return await _context.Loans
                .Include(l => l.Member)
                .Include(l => l.LoanDetails!)
                    .ThenInclude(ld => ld.Book!)
                        .ThenInclude(b => b.Author)
                .FirstOrDefaultAsync(l => l.LoanId == loanId);
        }

        /// <summary>
        /// Lấy phiếu mượn theo Member ID
        /// </summary>
        public async Task<List<Loan>> GetByMemberIdAsync(int memberId)
        {
            return await _context.Loans
                .Include(l => l.Member)
                .Include(l => l.LoanDetails!)
                    .ThenInclude(ld => ld.Book)
                .Where(l => l.MemberId == memberId)
                .OrderByDescending(l => l.LoanDate)
                .ToListAsync();
        }

        /// <summary>
        /// Lấy các phiếu mượn quá hạn (chưa trả và quá ngày hạn trả)
        /// </summary>
        public async Task<List<Loan>> GetOverdueLoansAsync()
        {
            var today = DateTime.Today;
            return await _context.Loans
                .Include(l => l.Member)
                .Include(l => l.LoanDetails!)
                    .ThenInclude(ld => ld.Book)
                .Where(l => l.Status != "Đã trả" && l.DueDate < today)
                .OrderBy(l => l.DueDate)
                .ToListAsync();
        }

        /// <summary>
        /// Lấy các phiếu mượn đang hoạt động (chưa trả)
        /// </summary>
        public async Task<List<Loan>> GetActiveLoansAsync()
        {
            return await _context.Loans
                .Include(l => l.Member)
                .Include(l => l.LoanDetails!)
                    .ThenInclude(ld => ld.Book)
                .Where(l => l.Status == "Đang mượn" || l.Status == "Quá hạn")
                .OrderByDescending(l => l.LoanDate)
                .ToListAsync();
        }
        #endregion

        #region CREATE - TẠO MỚI
        /// <summary>
        /// Tạo phiếu mượn mới + chi tiết mượn (WITH TRANSACTION)
        /// </summary>
        public async Task<Loan> CreateLoanAsync(Loan loan, List<int> bookIds)
        {
            var distinctBookIds = bookIds.Distinct().ToList();
            if (!distinctBookIds.Any())
                throw new ArgumentException("Chưa chọn sách");

            var strategy = _context.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await _context.Database.BeginTransactionAsync();

                try
                {
                    // 1. Chuẩn bị loan
                    loan.LoanDate = DateTime.Now;
                    loan.DueDate = DateTime.Now.AddDays(14);
                    loan.Status = "Borrowed";
                    loan.LoanDetails = new List<LoanDetail>(); // khởi tạo

                    // 2. Load sách + kiểm tra
                    var books = await _context.Books
                        .Where(b => distinctBookIds.Contains(b.BookId))
                        .ToListAsync();

                    if (books.Count != distinctBookIds.Count)
                        throw new KeyNotFoundException("Có sách không tồn tại");

                    // 3. Tạo chi tiết + giảm số lượng (chỉ dùng navigation!)
                    foreach (var book in books)
                    {
                        if (book.AvailableCopies <= 0)
                            throw new InvalidOperationException($"Sách '{book.Title}' đã hết!");

                        book.AvailableCopies--;

                        loan.LoanDetails.Add(new LoanDetail
                        {
                            BookId = book.BookId
                            // Không cần set LoanId, không cần set Loan
                        });
                    }

                    // 4. Add TỪ LOAN (không Add LoanDetail riêng)
                    _context.Loans.Add(loan);

                    // 5. Chỉ SaveChanges 1 lần duy nhất
                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                    // 6. Trả về đầy đủ
                    return await _context.Loans
                        .Include(l => l.LoanDetails).ThenInclude(ld => ld.Book)
                        .Include(l => l.Member)
                        .FirstAsync(l => l.LoanId == loan.LoanId);
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            });
        }
        #endregion

        #region UPDATE - CẬP NHẬT
        /// <summary>
        /// Cập nhật trạng thái phiếu mượn
        /// </summary>
        public async Task<bool> UpdateStatusAsync(int loanId, string newStatus)
        {
            var loan = await _context.Loans.FindAsync(loanId);
            if (loan == null) return false;

            loan.Status = newStatus;
            await _context.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// Cập nhật toàn bộ thông tin phiếu mượn
        /// </summary>
        public async Task<bool> UpdateAsync(Loan loan)
        {
            var existingLoan = await _context.Loans.FindAsync(loan.LoanId);
            if (existingLoan == null) return false;

            _context.Entry(existingLoan).CurrentValues.SetValues(loan);
            await _context.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// Trả sách và hoàn trả số lượng (WITH TRANSACTION)
        /// </summary>
        public async Task<bool> ReturnBooksAsync(int loanId)
        {
            var strategy = _context.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    var loan = await GetByIdAsync(loanId);
                    if (loan == null) return false;

                    // 1. Cập nhật trạng thái thành "Đã trả"
                    loan.Status = "Đã trả";

                    // 2. Hoàn trả số lượng sách
                    foreach (var detail in loan.LoanDetails ?? new List<LoanDetail>())
                    {
                        var book = await _context.Books.FindAsync(detail.BookId);
                        if (book != null)
                        {
                            book.AvailableCopies++;
                        }
                    }

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();
                    return true;
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            });
        }
        #endregion

        #region DELETE - XÓA
        /// <summary>
        /// Xóa phiếu mượn (hủy phiếu và hoàn trả số lượng sách)
        /// </summary>
        public async Task<bool> DeleteAsync(int loanId)
        {
            var strategy = _context.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    var loan = await _context.Loans
                        .Include(l => l.LoanDetails)
                        .FirstOrDefaultAsync(l => l.LoanId == loanId);

                    if (loan == null) return false;

                    // 1. Hoàn trả số lượng sách nếu chưa trả
                    if (loan.Status != "Đã trả")
                    {
                        foreach (var detail in loan.LoanDetails ?? new List<LoanDetail>())
                        {
                            var book = await _context.Books.FindAsync(detail.BookId);
                            if (book != null)
                            {
                                book.AvailableCopies++;
                            }
                        }
                    }

                    // 2. Xóa chi tiết mượn
                    _context.LoanDetails.RemoveRange(loan.LoanDetails!);

                    // 3. Xóa phiếu mượn
                    _context.Loans.Remove(loan);

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();
                    return true;
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            });
        }
        #endregion

        #region STATISTICS - THỐNG KÊ
        /// <summary>
        /// Đếm số phiếu mượn theo trạng thái
        /// </summary>
        public async Task<Dictionary<string, int>> GetStatisticsAsync()
        {
            var allLoans = await _context.Loans.ToListAsync();
            var today = DateTime.Today;

            return new Dictionary<string, int>
            {
                ["Tổng phiếu"] = allLoans.Count,
                ["Đang mượn"] = allLoans.Count(l => l.Status == "Đang mượn"),
                ["Đã trả"] = allLoans.Count(l => l.Status == "Đã trả"),
                ["Quá hạn"] = allLoans.Count(l => l.Status == "Quá hạn")
            };
        }

        /// <summary>
        /// Đếm tổng số sách đang được mượn
        /// </summary>
        public async Task<int> CountBorrowedBooksAsync()
        {
            return await _context.LoanDetails
                .Where(ld => ld.Loan!.Status != "Đã trả")
                .CountAsync();
        }
        #endregion

        #region AUTO UPDATE - TỰ ĐỘNG CẬP NHẬT
        /// <summary>
        /// Tự động cập nhật trạng thái quá hạn
        /// </summary>
        public async Task<int> AutoUpdateOverdueStatusAsync()
        {
            var today = DateTime.Today;
            var overdueLoans = await _context.Loans
                .Where(l => l.Status != "Đã trả"
                    && l.DueDate < today
                    && l.Status != "Quá hạn")
                .ToListAsync();

            foreach (var loan in overdueLoans)
            {
                loan.Status = "Quá hạn";
            }

            if (overdueLoans.Any())
                await _context.SaveChangesAsync();

            return overdueLoans.Count;
        }
        #endregion
    }
}