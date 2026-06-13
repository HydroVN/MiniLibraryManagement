using System.ComponentModel.DataAnnotations;

namespace MiniLibraryManagement.Models
{
    public class Publisher
    {
        [Key]
        public int PublisherId { get; set; }

        [Required(ErrorMessage = "Tên nhà xuất bản là bắt buộc.")]
        [StringLength(150, ErrorMessage = "Tên nhà xuất bản không được vượt quá 150 ký tự.")]
        [Display(Name = "Tên nhà xuất bản")]
        public string Name { get; set; } = string.Empty;

        [StringLength(250, ErrorMessage = "Địa chỉ không được vượt quá 250 ký tự.")]
        [Display(Name = "Địa chỉ")]
        public string? Address { get; set; }

        [StringLength(20, ErrorMessage = "Số điện thoại không được vượt quá 20 ký tự.")]
        [Display(Name = "Số điện thoại liên hệ")]
        [Phone]
        public string? ContactNumber { get; set; }

        // Navigation property
        public virtual ICollection<Book> Books { get; set; } = new List<Book>();
    }
}
