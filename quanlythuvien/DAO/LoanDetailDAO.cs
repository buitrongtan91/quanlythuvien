// LoanDetailDAO.cs
using DAO;
using Microsoft.EntityFrameworkCore;
using quanlythuvien.Entities;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace quanlythuvien.DAO
{
    public class LoanDetailDAO
    {
        private readonly AppDbContext _context;

        public LoanDetailDAO(AppDbContext context)
        {
            _context = context;
        }

        // Lấy chi tiết mượn theo phiếu mượn
        public async Task<List<LoanDetail>> GetByLoanIdAsync(int loanId)
        {
            return await _context.LoanDetails
                .Include(ld => ld.Book)
                .Include(ld => ld.Loan)
                .Where(ld => ld.LoanId == loanId)
                .ToListAsync();
        }

        // Lấy tất cả chi tiết mượn
        public async Task<List<LoanDetail>> GetAllAsync()
        {
            return await _context.LoanDetails
                .Include(ld => ld.Book)
                .Include(ld => ld.Loan)
                .ToListAsync();
        }

        // Thêm chi tiết mượn (thường dùng trong transaction)
        public void AddRange(List<LoanDetail> details)
        {
            _context.LoanDetails.AddRange(details);
        }

        // Xóa chi tiết mượn theo phiếu
        public async Task RemoveByLoanIdAsync(int loanId)
        {
            var details = await _context.LoanDetails
                .Where(ld => ld.LoanId == loanId)
                .ToListAsync();

            _context.LoanDetails.RemoveRange(details);
        }
    }
}