using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace quanlythuvien.Entities
{
    [Table("return")]
    public class Return
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ReturnId { get; set; }
        public DateTime ReturnDate { get; set; }

        public int LoanId { get; set; }
        public Loan? Loan { get; set; }
        public List<ReturnDetail>? ReturnDetails { get; set; }
    }
}