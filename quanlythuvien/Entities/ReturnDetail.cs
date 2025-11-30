using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace quanlythuvien.Entities
{
    [Table("return_detail")]
    public class ReturnDetail
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ReturnDetailId { get; set; }

        public int BookId { get; set; }
        public Book? Book { get; set; }
        public int ReturnId { get; set; }
        public Return? Return { get; set; }

    }
}