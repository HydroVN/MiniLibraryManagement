using MiniLibraryManagement.Models;
using MiniLibraryManagement.Repositories;

namespace MiniLibraryManagement.Services
{
    public class BorrowService : IBorrowService
    {
        private readonly IUnitOfWork _unitOfWork;

        public BorrowService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<BorrowRecord?> GetBorrowRecordByIdAsync(int id)
        {
            var record = await _unitOfWork.Borrows.GetBorrowRecordWithDetailsAsync(id);
            if (record != null)
            {
                if (record.Status == "Borrowed" && record.DueDate < DateTime.Now)
                {
                    record.Status = "Overdue";
                    _unitOfWork.Borrows.Update(record);
                    await _unitOfWork.CompleteAsync();
                }
            }
            return record;
        }

        public async Task<IEnumerable<BorrowRecord>> GetAllBorrowRecordsAsync()
        {
            var records = await _unitOfWork.Borrows.GetBorrowRecordsWithDetailsAsync();
            bool hasUpdates = false;
            foreach (var record in records)
            {
                if (record.Status == "Borrowed" && record.DueDate < DateTime.Now)
                {
                    record.Status = "Overdue";
                    _unitOfWork.Borrows.Update(record);
                    hasUpdates = true;
                }
            }
            if (hasUpdates)
            {
                await _unitOfWork.CompleteAsync();
            }
            return records;
        }

        public async Task<IEnumerable<BorrowRecord>> GetBorrowHistoryByUserIdAsync(int userId)
        {
            var records = await _unitOfWork.Borrows.GetBorrowHistoryByUserIdAsync(userId);
            bool hasUpdates = false;
            foreach (var record in records)
            {
                if (record.Status == "Borrowed" && record.DueDate < DateTime.Now)
                {
                    record.Status = "Overdue";
                    _unitOfWork.Borrows.Update(record);
                    hasUpdates = true;
                }
            }
            if (hasUpdates)
            {
                await _unitOfWork.CompleteAsync();
            }
            return records;
        }

        public async Task<IEnumerable<BorrowRecord>> GetOverdueRecordsAsync()
        {
            await GetAllBorrowRecordsAsync();
            return await _unitOfWork.Borrows.GetOverdueRecordsAsync();
        }

        public async Task<(bool Success, string Message)> BorrowBooksAsync(int userId, List<int> bookIds, int durationDays, string? notes)
        {
            if (bookIds == null || !bookIds.Any())
            {
                return (false, "Không có sách nào được chọn để mượn.");
            }

            var booksToBorrow = new List<Book>();
            foreach (var bookId in bookIds)
            {
                var book = await _unitOfWork.Books.GetByIdAsync(bookId);
                if (book == null)
                {
                    return (false, $"Không tìm thấy sách có mã ID {bookId}.");
                }
                if (book.AvailableQuantity <= 0)
                {
                    return (false, $"Sách '{book.Title}' đã hết bản sao sẵn có trong thư viện.");
                }
                booksToBorrow.Add(book);
            }

            var activeRecords = await _unitOfWork.Borrows.FindAsync(br => br.UserId == userId && br.ActualReturnDate == null);
            foreach (var activeRecord in activeRecords)
            {
                var details = await _unitOfWork.BorrowDetails.FindAsync(bd => bd.BorrowRecordId == activeRecord.BorrowRecordId);
                foreach (var detail in details)
                {
                    if (bookIds.Contains(detail.BookId))
                    {
                        var dupBook = booksToBorrow.First(b => b.BookId == detail.BookId);
                        return (false, $"Độc giả này hiện đang mượn cuốn sách '{dupBook.Title}' và chưa trả lại.");
                    }
                }
            }

            var borrowRecord = new BorrowRecord
            {
                UserId = userId,
                BorrowDate = DateTime.Now,
                DueDate = DateTime.Now.AddDays(durationDays),
                Status = "Borrowed",
                Notes = notes
            };

            await _unitOfWork.Borrows.AddAsync(borrowRecord);
            await _unitOfWork.CompleteAsync();

            foreach (var book in booksToBorrow)
            {
                var detail = new BorrowDetail
                {
                    BorrowRecordId = borrowRecord.BorrowRecordId,
                    BookId = book.BookId
                };
                await _unitOfWork.BorrowDetails.AddAsync(detail);

                book.AvailableQuantity -= 1;
                _unitOfWork.Books.Update(book);
            }

            await _unitOfWork.CompleteAsync();
            return (true, "Ghi nhận mượn sách thành công.");
        }

        public async Task<(bool Success, string Message)> ReturnBookRecordAsync(int borrowRecordId, string? notes)
        {
            var record = await _unitOfWork.Borrows.GetBorrowRecordWithDetailsAsync(borrowRecordId);
            if (record == null)
            {
                return (false, "Không tìm thấy thông tin phiếu mượn.");
            }

            if (record.ActualReturnDate.HasValue)
            {
                return (false, "Phiếu mượn này đã được đánh dấu trả sách trước đó.");
            }

            record.ActualReturnDate = DateTime.Now;
            record.Status = "Returned";
            if (!string.IsNullOrWhiteSpace(notes))
            {
                record.Notes = record.Notes + " | Ghi chú trả: " + notes;
            }

            foreach (var detail in record.BorrowDetails)
            {
                if (detail.Book != null)
                {
                    detail.Book.AvailableQuantity = Math.Min(detail.Book.Quantity, detail.Book.AvailableQuantity + 1);
                    _unitOfWork.Books.Update(detail.Book);
                }
            }

            _unitOfWork.Borrows.Update(record);
            await _unitOfWork.CompleteAsync();

            return (true, "Ghi nhận trả sách thành công.");
        }

        public int CalculateLateDays(BorrowRecord record)
        {
            var endDate = record.ActualReturnDate ?? DateTime.Now;
            if (endDate > record.DueDate)
            {
                return (endDate - record.DueDate).Days;
            }
            return 0;
        }
    }
}
