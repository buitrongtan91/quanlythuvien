using System.ComponentModel.DataAnnotations;

namespace quanlythuvien.DTO
{
    public class BookCreateUpdateDTO
    {
        [Required(ErrorMessage = "Tên sách là bắt buộc")]
        [StringLength(200, ErrorMessage = "Tên sách không được vượt quá 200 ký tự")]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required(ErrorMessage = "Năm xuất bản là bắt buộc")]
        [RegularExpression(@"^\d{4}$", ErrorMessage = "Năm xuất bản phải là 4 chữ số")]
        public string PublicationYear { get; set; } = string.Empty;

        [StringLength(50)]
        public string Language { get; set; } = "Tiếng Việt";

        [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn Nhà xuất bản")]
        public int PublisherId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn Thể loại")]
        public int CategoryId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn Tác giả")]
        public int AuthorId { get; set; }
        public string? CoverImage { get; set; } = null;
    }
}