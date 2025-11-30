using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace quanlythuvien.Entities
{
    [Table("fine")]
    public class Fine
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int FineId { get; set; }
        public string Reason { get; set; } = string.Empty;
        public int Amount { get; set; }

        public int ReturnDetailId { get; set; }
        public ReturnDetail? ReturnDetail { get; set; }


    }
}