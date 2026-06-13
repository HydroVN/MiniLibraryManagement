using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniLibraryManagement.Models
{
    public class Book
    {
        [Key]
        public int BookId { get; set; }

        [Required(ErrorMessage = "Tiêu đề sách là bắt buộc.")]
        [StringLength(250, ErrorMessage = "Tiêu đề sách không được vượt quá 250 ký tự.")]
        [Display(Name = "Tiêu đề")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mã ISBN là bắt buộc.")]
        [StringLength(20, ErrorMessage = "Mã ISBN không được vượt quá 20 ký tự.")]
        [Display(Name = "Mã ISBN")]
        public string ISBN { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn tác giả.")]
        [Display(Name = "Tác giả")]
        public int AuthorId { get; set; }

        [ForeignKey("AuthorId")]
        [Display(Name = "Tác giả")]
        public virtual Author? Author { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn danh mục.")]
        [Display(Name = "Danh mục")]
        public int CategoryId { get; set; }

        [ForeignKey("CategoryId")]
        [Display(Name = "Danh mục")]
        public virtual Category? Category { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn nhà xuất bản.")]
        [Display(Name = "Nhà xuất bản")]
        public int PublisherId { get; set; }

        [ForeignKey("PublisherId")]
        [Display(Name = "Nhà xuất bản")]
        public virtual Publisher? Publisher { get; set; }

        [Required(ErrorMessage = "Năm xuất bản là bắt buộc.")]
        [Range(1000, 2100, ErrorMessage = "Năm xuất bản phải nằm trong khoảng từ 1000 đến 2100.")]
        [Display(Name = "Năm xuất bản")]
        public int PublicationYear { get; set; }

        [Required(ErrorMessage = "Số lượng là bắt buộc.")]
        [Range(0, 10000, ErrorMessage = "Số lượng không được âm.")]
        [Display(Name = "Tổng số lượng")]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "Số lượng sẵn có là bắt buộc.")]
        [Range(0, 10000, ErrorMessage = "Số lượng sẵn có không được âm.")]
        [Display(Name = "Số lượng sẵn có")]
        public int AvailableQuantity { get; set; }

        [StringLength(2000, ErrorMessage = "Mô tả không được vượt quá 2000 ký tự.")]
        [Display(Name = "Mô tả tóm tắt")]
        public string? Description { get; set; }

        [Display(Name = "Ảnh bìa sách")]
        public string? CoverImage { get; set; }

        [Display(Name = "Ngày tạo")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // Navigation property for borrow details
        public virtual ICollection<BorrowDetail> BorrowDetails { get; set; } = new List<BorrowDetail>();
    }
}
