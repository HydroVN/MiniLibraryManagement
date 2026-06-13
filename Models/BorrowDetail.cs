using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniLibraryManagement.Models
{
    public class BorrowDetail
    {
        [Key]
        public int BorrowDetailId { get; set; }

        [Required]
        [Display(Name = "Borrow Record")]
        public int BorrowRecordId { get; set; }

        [ForeignKey("BorrowRecordId")]
        public virtual BorrowRecord? BorrowRecord { get; set; }

        [Required]
        [Display(Name = "Book")]
        public int BookId { get; set; }

        [ForeignKey("BookId")]
        public virtual Book? Book { get; set; }

        [StringLength(500, ErrorMessage = "Notes cannot exceed 500 characters.")]
        public string? Notes { get; set; }
    }
}
