using Microsoft.AspNetCore.Identity;
using MiniLibraryManagement.Models;

namespace MiniLibraryManagement.Data
{
    public static class DbInitializer
    {
        public static async Task InitializeAsync(LibraryDbContext context, UserManager<ApplicationUser> userManager, RoleManager<ApplicationRole> roleManager)
        {
            // Ensure database is created
            context.Database.EnsureCreated();

            // 1. Seed Roles
            string[] roleNames = { "Admin", "User" };
            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new ApplicationRole(roleName));
                }
            }

            // 2. Seed Admin User
            var adminUser = await userManager.FindByNameAsync("admin");
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = "admin",
                    Email = "admin@library.com",
                    FullName = "Quản trị viên Thư viện",
                    EmailConfirmed = true,
                    IsLocked = false
                };
                var result = await userManager.CreateAsync(adminUser, "AdminPassword123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }

            // 3. Seed Standard User
            var normalUser = await userManager.FindByNameAsync("user");
            if (normalUser == null)
            {
                normalUser = new ApplicationUser
                {
                    UserName = "user",
                    Email = "user@library.com",
                    FullName = "Nguyễn Văn A",
                    EmailConfirmed = true,
                    IsLocked = false
                };
                var result = await userManager.CreateAsync(normalUser, "UserPassword123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(normalUser, "User");
                }
            }

            // 4. Seed Categories
            if (!context.Categories.Any())
            {
                context.Categories.AddRange(
                    new Category { Name = "Khoa học viễn tưởng", Description = "Thể loại giả tưởng khám phá các khái niệm sáng tạo như khoa học và công nghệ tương lai." },
                    new Category { Name = "Công nghệ thông tin", Description = "Sách liên quan đến khoa học máy tính, lập trình, kỹ thuật phần mềm và phần cứng." },
                    new Category { Name = "Lịch sử", Description = "Tài liệu nghiên cứu và ghi chép về các sự kiện, nền văn minh và nhân vật lịch sử." },
                    new Category { Name = "Tiểu sử - Hồi ký", Description = "Mô tả chi tiết về cuộc đời của một người do người khác viết hoặc tự viết." },
                    new Category { Name = "Văn học cổ điển", Description = "Các tác phẩm tiểu thuyết và truyện ngắn có giá trị nghệ thuật bền vững theo thời gian." }
                );
                context.SaveChanges();
            }

            // 5. Seed Authors
            if (!context.Authors.Any())
            {
                context.Authors.AddRange(
                    new Author { FullName = "George Orwell", Biography = "Nhà văn, nhà báo người Anh, nổi tiếng với các tác phẩm như Chuyện ở nông trại và Một chín tám tư.", BirthDate = new DateTime(1903, 6, 25) },
                    new Author { FullName = "Martin Fowler", Biography = "Nhà phát triển phần mềm người Anh, tác giả và diễn giả quốc tế về các chủ đề thiết kế phần mềm.", BirthDate = new DateTime(1963, 12, 18) },
                    new Author { FullName = "Isaac Asimov", Biography = "Nhà văn Mỹ gốc Nga, giáo sư hóa sinh tại Đại học Boston, nổi tiếng với thể loại khoa học viễn tưởng.", BirthDate = new DateTime(1920, 1, 2) },
                    new Author { FullName = "Walter Isaacson", Biography = "Tác giả, nhà báo người Mỹ, nổi tiếng với các cuốn tiểu sử của Steve Jobs, Albert Einstein và Leonardo da Vinci.", BirthDate = new DateTime(1952, 5, 20) },
                    new Author { FullName = "Robert C. Martin", Biography = "Kỹ sư phần mềm người Mỹ, còn được biết đến với tên gọi 'Uncle Bob', đồng tác giả của Tuyên ngôn Agile.", BirthDate = new DateTime(1952, 12, 5) }
                );
                context.SaveChanges();
            }

            // 6. Seed Publishers
            if (!context.Publishers.Any())
            {
                context.Publishers.AddRange(
                    new Publisher { Name = "NXB Trẻ", Address = "161B Lý Chính Thắng, Quận 3, TP. Hồ Chí Minh", ContactNumber = "028-39316289" },
                    new Publisher { Name = "NXB Kim Đồng", Address = "55 Quang Trung, Hai Bà Trưng, Hà Nội", ContactNumber = "024-39434730" },
                    new Publisher { Name = "NXB Giáo Dục", Address = "81 Trần Hưng Đạo, Hoàn Kiếm, Hà Nội", ContactNumber = "024-38220801" },
                    new Publisher { Name = "NXB Tổng hợp TP.HCM", Address = "62 Nguyễn Thị Minh Khai, Quận 1, TP. Hồ Chí Minh", ContactNumber = "028-38225340" },
                    new Publisher { Name = "NXB Hội Nhà Văn", Address = "65 Nguyễn Du, Hai Bà Trưng, Hà Nội", ContactNumber = "024-38222135" }
                );
                context.SaveChanges();
            }

            // 7. Seed Books
            if (!context.Books.Any())
            {
                var orwell = context.Authors.First(a => a.FullName == "George Orwell");
                var fowler = context.Authors.First(a => a.FullName == "Martin Fowler");
                var asimov = context.Authors.First(a => a.FullName == "Isaac Asimov");
                var isaacson = context.Authors.First(a => a.FullName == "Walter Isaacson");
                var uncleBob = context.Authors.First(a => a.FullName == "Robert C. Martin");

                var classic = context.Categories.First(c => c.Name == "Văn học cổ điển");
                var tech = context.Categories.First(c => c.Name == "Công nghệ thông tin");
                var sciFi = context.Categories.First(c => c.Name == "Khoa học viễn tưởng");
                var biography = context.Categories.First(c => c.Name == "Tiểu sử - Hồi ký");

                var nxbTre = context.Publishers.First(p => p.Name == "NXB Trẻ");
                var nxbGiaoDuc = context.Publishers.First(p => p.Name == "NXB Giáo Dục");
                var nxbTongHop = context.Publishers.First(p => p.Name == "NXB Tổng hợp TP.HCM");

                context.Books.AddRange(
                    new Book
                    {
                        Title = "Một Chín Tám Tư (1984)",
                        ISBN = "9786049876543",
                        AuthorId = orwell.AuthorId,
                        CategoryId = classic.CategoryId,
                        PublisherId = nxbTre.PublisherId,
                        PublicationYear = 2020,
                        Quantity = 10,
                        AvailableQuantity = 8,
                        Description = "Winston Smith đấu tranh chống lại sự kiểm soát và áp bức của Đảng tại Oceania, nơi mà 'Anh Cả' luôn theo dõi mọi hành động của con người.",
                        CoverImage = "/images/1984.jpg",
                        CreatedDate = DateTime.Now.AddDays(-30)
                    },
                    new Book
                    {
                        Title = "Refactoring: Cải thiện thiết kế mã nguồn hiện có",
                        ISBN = "9786049876599",
                        AuthorId = fowler.AuthorId,
                        CategoryId = tech.CategoryId,
                        PublisherId = nxbGiaoDuc.PublisherId,
                        PublicationYear = 2019,
                        Quantity = 5,
                        AvailableQuantity = 4,
                        Description = "Hướng dẫn chi tiết về cấu trúc lại mã nguồn hiện tại mà không làm thay đổi hành vi bên ngoài của nó, giúp mã dễ đọc và bảo trì hơn.",
                        CoverImage = "/images/refactoring.jpg",
                        CreatedDate = DateTime.Now.AddDays(-28)
                    },
                    new Book
                    {
                        Title = "Foundation: Thiết lập Đế chế",
                        ISBN = "9786049876335",
                        AuthorId = asimov.AuthorId,
                        CategoryId = sciFi.CategoryId,
                        PublisherId = nxbTre.PublisherId,
                        PublicationYear = 2021,
                        Quantity = 12,
                        AvailableQuantity = 12,
                        Description = "Cuốn tiểu thuyết đầu tiên trong bộ ba tác phẩm khoa học viễn tưởng kinh điển Foundation của Isaac Asimov kể về sự sụp đổ của một đế chế ngân hà.",
                        CoverImage = "/images/foundation.jpg",
                        CreatedDate = DateTime.Now.AddDays(-25)
                    },
                    new Book
                    {
                        Title = "Steve Jobs - Tiểu sử chính thức",
                        ISBN = "9786049876853",
                        AuthorId = isaacson.AuthorId,
                        CategoryId = biography.CategoryId,
                        PublisherId = nxbTongHop.PublisherId,
                        PublicationYear = 2012,
                        Quantity = 8,
                        AvailableQuantity = 7,
                        Description = "Cuốn sách dựa trên hơn bốn mươi cuộc phỏng vấn với Steve Jobs được thực hiện trong hai năm, kể về câu chuyện đầy thăng trầm của cuộc đời ông.",
                        CoverImage = "/images/stevejobs.jpg",
                        CreatedDate = DateTime.Now.AddDays(-20)
                    },
                    new Book
                    {
                        Title = "Clean Code: Cẩm nang lập trình sạch",
                        ISBN = "9786049876084",
                        AuthorId = uncleBob.AuthorId,
                        CategoryId = tech.CategoryId,
                        PublisherId = nxbGiaoDuc.PublisherId,
                        PublicationYear = 2018,
                        Quantity = 15,
                        AvailableQuantity = 14,
                        Description = "Mã nguồn xấu có thể hoạt động được. Nhưng nếu nó không sạch, nó có thể kéo sập một dự án phát triển phần mềm. Uncle Bob mang đến những nguyên lý lập trình cốt lõi.",
                        CoverImage = "/images/cleancode.jpg",
                        CreatedDate = DateTime.Now.AddDays(-15)
                    }
                );
                context.SaveChanges();
            }

            // 8. Seed BorrowRecords & Details
            if (!context.BorrowRecords.Any() && context.Books.Any())
            {
                var userObj = await userManager.FindByNameAsync("user");
                var b1 = context.Books.First(b => b.Title.StartsWith("Một Chín Tám Tư"));
                var b2 = context.Books.First(b => b.Title.StartsWith("Refactoring"));
                var b3 = context.Books.First(b => b.Title.StartsWith("Steve Jobs"));
                var b4 = context.Books.First(b => b.Title.StartsWith("Clean Code"));

                if (userObj != null)
                {
                    // Record 1: Completed, returned
                    var record1 = new BorrowRecord
                    {
                        UserId = userObj.Id,
                        BorrowDate = DateTime.Now.AddDays(-20),
                        DueDate = DateTime.Now.AddDays(-6),
                        ActualReturnDate = DateTime.Now.AddDays(-7),
                        Status = "Returned",
                        Notes = "Đã trả lại trong tình trạng tốt, không rách nát"
                    };
                    context.BorrowRecords.Add(record1);
                    context.SaveChanges();

                    context.BorrowDetails.Add(new BorrowDetail { BorrowRecordId = record1.BorrowRecordId, BookId = b1.BookId });
                    context.BorrowDetails.Add(new BorrowDetail { BorrowRecordId = record1.BorrowRecordId, BookId = b2.BookId });

                    // Record 2: Active, not returned yet
                    var record2 = new BorrowRecord
                    {
                        UserId = userObj.Id,
                        BorrowDate = DateTime.Now.AddDays(-10),
                        DueDate = DateTime.Now.AddDays(4),
                        ActualReturnDate = null,
                        Status = "Borrowed",
                        Notes = "Thành viên mượn học tập, vui lòng giữ gìn cẩn thận"
                    };
                    context.BorrowRecords.Add(record2);
                    context.SaveChanges();

                    context.BorrowDetails.Add(new BorrowDetail { BorrowRecordId = record2.BorrowRecordId, BookId = b3.BookId });

                    // Record 3: Active, overdue
                    var record3 = new BorrowRecord
                    {
                        UserId = userObj.Id,
                        BorrowDate = DateTime.Now.AddDays(-17),
                        DueDate = DateTime.Now.AddDays(-3),
                        ActualReturnDate = null,
                        Status = "Overdue",
                        Notes = "Cần liên hệ nhắc nhở trả sách gấp"
                    };
                    context.BorrowRecords.Add(record3);
                    context.SaveChanges();

                    context.BorrowDetails.Add(new BorrowDetail { BorrowRecordId = record3.BorrowRecordId, BookId = b4.BookId });

                    context.SaveChanges();
                }
            }
        }
    }
}
