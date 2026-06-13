using System.ComponentModel.DataAnnotations;

namespace MiniLibraryManagement.Models
{
    public class Author
    {
        [Key]
        public int AuthorId { get; set; }

        [Required(ErrorMessage = "Họ tên tác giả là bắt buộc.")]
        [StringLength(150, ErrorMessage = "Họ tên tác giả không được vượt quá 150 ký tự.")]
        [Display(Name = "Họ và tên")]
        public string FullName { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "Tiểu sử không được vượt quá 1000 ký tự.")]
        [Display(Name = "Tiểu sử")]
        public string? Biography { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Ngày sinh")]
        public DateTime? BirthDate { get; set; }

        // Navigation property
        public virtual ICollection<Book> Books { get; set; } = new List<Book>();
    }
}
