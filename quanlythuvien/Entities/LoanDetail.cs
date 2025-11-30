using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace quanlythuvien.Entities
{
    [Table("loan_detail")]
    public class LoanDetail
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int LoanDetailId { get; set; }

        public int LoanId { get; set; }
        public Loan? Loan { get; set; }
        public int BookId { get; set; }
        public Book? Book { get; set; }
    }
}