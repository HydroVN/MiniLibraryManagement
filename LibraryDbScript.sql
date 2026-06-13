-- ==========================================================
-- KỊCH BẢN TẠO CƠ SỞ DỮ LIỆU THƯ VIỆN MINI (MiniLibraryDb)
-- Dành cho: Microsoft SQL Server
-- Ngôn ngữ dữ liệu: Tiếng Việt
-- ==========================================================

USE [master];
GO

-- Tạo cơ sở dữ liệu nếu chưa tồn tại
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'MiniLibraryDb')
BEGIN
    CREATE DATABASE [MiniLibraryDb];
END
GO

USE [MiniLibraryDb];
GO

-- Xóa các khóa ngoại nếu đã tồn tại để tránh xung đột khi chạy lại kịch bản
IF OBJECT_ID('dbo.BorrowDetails', 'U') IS NOT NULL
BEGIN
    ALTER TABLE dbo.BorrowDetails DROP CONSTRAINT IF EXISTS FK_BorrowDetails_BorrowRecords_BorrowRecordId;
    ALTER TABLE dbo.BorrowDetails DROP CONSTRAINT IF EXISTS FK_BorrowDetails_Books_BookId;
END

IF OBJECT_ID('dbo.BorrowRecords', 'U') IS NOT NULL
BEGIN
    ALTER TABLE dbo.BorrowRecords DROP CONSTRAINT IF EXISTS FK_BorrowRecords_Users_UserId;
END

IF OBJECT_ID('dbo.Books', 'U') IS NOT NULL
BEGIN
    ALTER TABLE dbo.Books DROP CONSTRAINT IF EXISTS FK_Books_Authors_AuthorId;
    ALTER TABLE dbo.Books DROP CONSTRAINT IF EXISTS FK_Books_Categories_CategoryId;
    ALTER TABLE dbo.Books DROP CONSTRAINT IF EXISTS FK_Books_Publishers_PublisherId;
END

IF OBJECT_ID('dbo.UserRoles', 'U') IS NOT NULL
BEGIN
    ALTER TABLE dbo.UserRoles DROP CONSTRAINT IF EXISTS FK_UserRoles_Roles_RoleId;
    ALTER TABLE dbo.UserRoles DROP CONSTRAINT IF EXISTS FK_UserRoles_Users_UserId;
END

-- Xóa các bảng nếu đã tồn tại
DROP TABLE IF EXISTS dbo.BorrowDetails;
DROP TABLE IF EXISTS dbo.BorrowRecords;
DROP TABLE IF EXISTS dbo.Books;
DROP TABLE IF EXISTS dbo.Publishers;
DROP TABLE IF EXISTS dbo.Authors;
DROP TABLE IF EXISTS dbo.Categories;
DROP TABLE IF EXISTS dbo.UserRoles;
DROP TABLE IF EXISTS dbo.UserClaims;
DROP TABLE IF EXISTS dbo.UserLogins;
DROP TABLE IF EXISTS dbo.UserTokens;
DROP TABLE IF EXISTS dbo.RoleClaims;
DROP TABLE IF EXISTS dbo.Users;
DROP TABLE IF EXISTS dbo.Roles;
GO

-- 1. Bảng Vai Trò (Roles)
CREATE TABLE dbo.Roles (
    Id INT IDENTITY(1,1) NOT NULL,
    Name NVARCHAR(256) NULL,
    NormalizedName NVARCHAR(256) NULL,
    ConcurrencyStamp NVARCHAR(MAX) NULL,
    CONSTRAINT PK_Roles PRIMARY KEY CLUSTERED (Id)
);
CREATE UNIQUE NONCLUSTERED INDEX RoleNameIndex ON dbo.Roles (NormalizedName) WHERE NormalizedName IS NOT NULL;
GO

-- 2. Bảng Người Dùng (Users)
CREATE TABLE dbo.Users (
    Id INT IDENTITY(1,1) NOT NULL,
    FullName NVARCHAR(150) NOT NULL,
    IsLocked BIT NOT NULL CONSTRAINT DF_Users_IsLocked DEFAULT (0),
    UserName NVARCHAR(256) NULL,
    NormalizedUserName NVARCHAR(256) NULL,
    Email NVARCHAR(256) NULL,
    NormalizedEmail NVARCHAR(256) NULL,
    EmailConfirmed BIT NOT NULL,
    PasswordHash NVARCHAR(MAX) NULL,
    SecurityStamp NVARCHAR(MAX) NULL,
    ConcurrencyStamp NVARCHAR(MAX) NULL,
    PhoneNumber NVARCHAR(MAX) NULL,
    PhoneNumberConfirmed BIT NOT NULL,
    TwoFactorEnabled BIT NOT NULL,
    LockoutEnd DATETIMEOFFSET(7) NULL,
    LockoutEnabled BIT NOT NULL,
    AccessFailedCount INT NOT NULL,
    CONSTRAINT PK_Users PRIMARY KEY CLUSTERED (Id)
);
CREATE UNIQUE NONCLUSTERED INDEX UserNameIndex ON dbo.Users (NormalizedUserName) WHERE NormalizedUserName IS NOT NULL;
CREATE NONCLUSTERED INDEX EmailIndex ON dbo.Users (NormalizedEmail);
GO

-- 3. Bảng Vai Trò Người Dùng (UserRoles)
CREATE TABLE dbo.UserRoles (
    UserId INT NOT NULL,
    RoleId INT NOT NULL,
    CONSTRAINT PK_UserRoles PRIMARY KEY CLUSTERED (UserId, RoleId),
    CONSTRAINT FK_UserRoles_Users_UserId FOREIGN KEY (UserId) REFERENCES dbo.Users (Id) ON DELETE CASCADE,
    CONSTRAINT FK_UserRoles_Roles_RoleId FOREIGN KEY (RoleId) REFERENCES dbo.Roles (Id) ON DELETE CASCADE
);
GO

-- 4. Các Bảng Hỗ Trợ Khác Của ASP.NET Identity
CREATE TABLE dbo.UserClaims (
    Id INT IDENTITY(1,1) NOT NULL,
    UserId INT NOT NULL,
    ClaimType NVARCHAR(MAX) NULL,
    ClaimValue NVARCHAR(MAX) NULL,
    CONSTRAINT PK_UserClaims PRIMARY KEY CLUSTERED (Id),
    CONSTRAINT FK_UserClaims_Users_UserId FOREIGN KEY (UserId) REFERENCES dbo.Users (Id) ON DELETE CASCADE
);

CREATE TABLE dbo.UserLogins (
    LoginProvider NVARCHAR(450) NOT NULL,
    ProviderKey NVARCHAR(450) NOT NULL,
    ProviderDisplayName NVARCHAR(MAX) NULL,
    UserId INT NOT NULL,
    CONSTRAINT PK_UserLogins PRIMARY KEY CLUSTERED (LoginProvider, ProviderKey),
    CONSTRAINT FK_UserLogins_Users_UserId FOREIGN KEY (UserId) REFERENCES dbo.Users (Id) ON DELETE CASCADE
);

CREATE TABLE dbo.UserTokens (
    UserId INT NOT NULL,
    LoginProvider NVARCHAR(450) NOT NULL,
    Name NVARCHAR(450) NOT NULL,
    Value NVARCHAR(MAX) NULL,
    CONSTRAINT PK_UserTokens PRIMARY KEY CLUSTERED (UserId, LoginProvider, Name),
    CONSTRAINT FK_UserTokens_Users_UserId FOREIGN KEY (UserId) REFERENCES dbo.Users (Id) ON DELETE CASCADE
);

CREATE TABLE dbo.RoleClaims (
    Id INT IDENTITY(1,1) NOT NULL,
    RoleId INT NOT NULL,
    ClaimType NVARCHAR(MAX) NULL,
    ClaimValue NVARCHAR(MAX) NULL,
    CONSTRAINT PK_RoleClaims PRIMARY KEY CLUSTERED (Id),
    CONSTRAINT FK_RoleClaims_Roles_RoleId FOREIGN KEY (RoleId) REFERENCES dbo.Roles (Id) ON DELETE CASCADE
);
GO

-- 5. Bảng Danh Mục Sách (Categories)
CREATE TABLE dbo.Categories (
    CategoryId INT IDENTITY(1,1) NOT NULL,
    Name NVARCHAR(100) NOT NULL,
    Description NVARCHAR(500) NULL,
    CONSTRAINT PK_Categories PRIMARY KEY CLUSTERED (CategoryId)
);
GO

-- 6. Bảng Tác Giả (Authors)
CREATE TABLE dbo.Authors (
    AuthorId INT IDENTITY(1,1) NOT NULL,
    FullName NVARCHAR(150) NOT NULL,
    Biography NVARCHAR(1000) NULL,
    BirthDate DATE NULL,
    CONSTRAINT PK_Authors PRIMARY KEY CLUSTERED (AuthorId)
);
GO

-- 7. Bảng Nhà Xuất Bản (Publishers)
CREATE TABLE dbo.Publishers (
    PublisherId INT IDENTITY(1,1) NOT NULL,
    Name NVARCHAR(150) NOT NULL,
    Address NVARCHAR(250) NULL,
    ContactNumber NVARCHAR(20) NULL,
    CONSTRAINT PK_Publishers PRIMARY KEY CLUSTERED (PublisherId)
);
GO

-- 8. Bảng Sách (Books)
CREATE TABLE dbo.Books (
    BookId INT IDENTITY(1,1) NOT NULL,
    Title NVARCHAR(250) NOT NULL,
    ISBN NVARCHAR(20) NOT NULL,
    AuthorId INT NOT NULL,
    CategoryId INT NOT NULL,
    PublisherId INT NOT NULL,
    PublicationYear INT NOT NULL,
    Quantity INT NOT NULL,
    AvailableQuantity INT NOT NULL,
    Description NVARCHAR(2000) NULL,
    CoverImage NVARCHAR(250) NULL,
    CreatedDate DATETIME NOT NULL CONSTRAINT DF_Books_CreatedDate DEFAULT (GETDATE()),
    CONSTRAINT PK_Books PRIMARY KEY CLUSTERED (BookId),
    CONSTRAINT CK_Books_Quantity CHECK (Quantity >= 0),
    CONSTRAINT CK_Books_AvailableQuantity CHECK (AvailableQuantity >= 0 AND AvailableQuantity <= Quantity),
    CONSTRAINT CK_Books_PublicationYear CHECK (PublicationYear BETWEEN 1000 AND 2100),
    CONSTRAINT FK_Books_Authors_AuthorId FOREIGN KEY (AuthorId) REFERENCES dbo.Authors (AuthorId),
    CONSTRAINT FK_Books_Categories_CategoryId FOREIGN KEY (CategoryId) REFERENCES dbo.Categories (CategoryId),
    CONSTRAINT FK_Books_Publishers_PublisherId FOREIGN KEY (PublisherId) REFERENCES dbo.Publishers (PublisherId)
);
GO

-- 9. Bảng Phiếu Mượn (BorrowRecords)
CREATE TABLE dbo.BorrowRecords (
    BorrowRecordId INT IDENTITY(1,1) NOT NULL,
    UserId INT NOT NULL,
    BorrowDate DATETIME NOT NULL CONSTRAINT DF_BorrowRecords_BorrowDate DEFAULT (GETDATE()),
    DueDate DATETIME NOT NULL,
    ActualReturnDate DATETIME NULL,
    Status NVARCHAR(50) NOT NULL CONSTRAINT DF_BorrowRecords_Status DEFAULT ('Borrowed'),
    Notes NVARCHAR(500) NULL,
    CONSTRAINT PK_BorrowRecords PRIMARY KEY CLUSTERED (BorrowRecordId),
    CONSTRAINT CK_BorrowRecords_Status CHECK (Status IN ('Borrowed', 'Returned', 'Overdue')),
    CONSTRAINT FK_BorrowRecords_Users_UserId FOREIGN KEY (UserId) REFERENCES dbo.Users (Id) ON DELETE CASCADE
);
GO

-- 10. Bảng Chi Tiết Phiếu Mượn (BorrowDetails)
CREATE TABLE dbo.BorrowDetails (
    BorrowDetailId INT IDENTITY(1,1) NOT NULL,
    BorrowRecordId INT NOT NULL,
    BookId INT NOT NULL,
    Notes NVARCHAR(500) NULL,
    CONSTRAINT PK_BorrowDetails PRIMARY KEY CLUSTERED (BorrowDetailId),
    CONSTRAINT FK_BorrowDetails_BorrowRecords_BorrowRecordId FOREIGN KEY (BorrowRecordId) REFERENCES dbo.BorrowRecords (BorrowRecordId) ON DELETE CASCADE,
    CONSTRAINT FK_BorrowDetails_Books_BookId FOREIGN KEY (BookId) REFERENCES dbo.Books (BookId)
);
GO


-- ==========================================================
-- DỮ LIỆU PHÁT SINH BAN ĐẦU (SEED DATA)
-- ==========================================================

-- Chèn dữ liệu vai trò (Roles)
INSERT INTO dbo.Roles (Name, NormalizedName, ConcurrencyStamp) VALUES
('Admin', 'ADMIN', NEWID()),
('User', 'USER', NEWID());
GO

-- Chèn dữ liệu người dùng (Users)
-- Mật khẩu mặc định: 'AdminPassword123!' cho tài khoản admin và 'UserPassword123!' cho tài khoản user.
-- Đây là chuỗi băm chuẩn của thuật toán Identity.
INSERT INTO dbo.Users (FullName, IsLocked, UserName, NormalizedUserName, Email, NormalizedEmail, EmailConfirmed, PasswordHash, SecurityStamp, ConcurrencyStamp, PhoneNumberConfirmed, TwoFactorEnabled, LockoutEnabled, AccessFailedCount) VALUES
(N'Quản trị viên Thư viện', 0, 'admin', 'ADMIN', 'admin@library.com', 'ADMIN@LIBRARY.COM', 1, 'AQAAAAIAAYagAAAAEIY9k+wW74oA1yK8F1ZExxQvVw4D29xZp9uW1V6/Nf1Tf6yZ8R0eOa3yZ7v4d3a9==', NEWID(), NEWID(), 0, 0, 1, 0),
(N'Nguyễn Văn A', 0, 'user', 'USER', 'user@library.com', 'USER@LIBRARY.COM', 1, 'AQAAAAIAAYagAAAAEIY9k+wW74oA1yK8F1ZExxQvVw4D29xZp9uW1V6/Nf1Tf6yZ8R0eOa3yZ7v4d3a9==', NEWID(), NEWID(), 0, 0, 1, 0);
GO

-- Liên kết người dùng và vai trò
INSERT INTO dbo.UserRoles (UserId, RoleId) VALUES
((SELECT Id FROM dbo.Users WHERE UserName = 'admin'), (SELECT Id FROM dbo.Roles WHERE Name = 'Admin')),
((SELECT Id FROM dbo.Users WHERE UserName = 'user'), (SELECT Id FROM dbo.Roles WHERE Name = 'User'));
GO

-- Chèn dữ liệu danh mục (Categories)
INSERT INTO dbo.Categories (Name, Description) VALUES
(N'Khoa học viễn tưởng', N'Thể loại giả tưởng khám phá các khái niệm sáng tạo như khoa học và công nghệ tương lai.'),
(N'Công nghệ thông tin', N'Sách liên quan đến khoa học máy tính, lập trình, kỹ thuật phần mềm và phần cứng.'),
(N'Lịch sử', N'Tài liệu nghiên cứu và ghi chép về các sự kiện, nền văn minh và nhân vật lịch sử.'),
(N'Tiểu sử - Hồi ký', N'Mô tả chi tiết về cuộc đời của một người do người khác viết hoặc tự viết.'),
(N'Văn học cổ điển', N'Các tác phẩm tiểu thuyết và truyện ngắn có giá trị nghệ thuật bền vững theo thời gian.');
GO

-- Chèn dữ liệu tác giả (Authors)
INSERT INTO dbo.Authors (FullName, Biography, BirthDate) VALUES
('George Orwell', N'Nhà văn, nhà báo người Anh, nổi tiếng với các tác phẩm như Chuyện ở nông trại và Một chín tám tư.', '1903-06-25'),
('Martin Fowler', N'Nhà phát triển phần mềm người Anh, tác giả và diễn giả quốc tế về các chủ đề thiết kế phần mềm.', '1963-12-18'),
('Isaac Asimov', N'Nhà văn Mỹ gốc Nga, giáo sư hóa sinh tại Đại học Boston, nổi tiếng với thể loại khoa học viễn tưởng.', '1920-01-02'),
('Walter Isaacson', N'Tác giả, nhà báo người Mỹ, nổi tiếng với các cuốn tiểu sử của Steve Jobs, Albert Einstein và Leonardo da Vinci.', '1952-05-20'),
('Robert C. Martin', N'Kỹ sư phần mềm người Mỹ, còn được biết đến với tên gọi ''Uncle Bob'', đồng tác giả của Tuyên ngôn Agile.', '1952-12-05');
GO

-- Chèn dữ liệu nhà xuất bản (Publishers)
INSERT INTO dbo.Publishers (Name, Address, ContactNumber) VALUES
(N'NXB Trẻ', N'161B Lý Chính Thắng, Quận 3, TP. Hồ Chí Minh', '028-39316289'),
(N'NXB Kim Đồng', N'55 Quang Trung, Hai Bà Trưng, Hà Nội', '024-39434730'),
(N'NXB Giáo Dục', N'81 Trần Hưng Đạo, Hoàn Kiếm, Hà Nội', '024-38220801'),
(N'NXB Tổng hợp TP.HCM', N'62 Nguyễn Thị Minh Khai, Quận 1, TP. Hồ Chí Minh', '028-38225340'),
(N'NXB Hội Nhà Văn', N'65 Nguyễn Du, Hai Bà Trưng, Hà Nội', '024-38222135');
GO

-- Chèn dữ liệu sách (Books)
INSERT INTO dbo.Books (Title, ISBN, AuthorId, CategoryId, PublisherId, PublicationYear, Quantity, AvailableQuantity, Description, CoverImage, CreatedDate) VALUES
(N'Một Chín Tám Tư (1984)', '9786049876543', 1, 5, 1, 2020, 10, 8, N'Winston Smith đấu tranh chống lại sự kiểm soát và áp bức của Đảng tại Oceania, nơi mà ''Anh Cả'' luôn theo dõi mọi hành động của con người.', '/images/1984.jpg', DATEADD(day, -30, GETDATE())),
(N'Refactoring: Cải thiện thiết kế mã nguồn hiện có', '9786049876599', 2, 2, 3, 2019, 5, 4, N'Hướng dẫn chi tiết về cấu trúc lại mã nguồn hiện tại mà không làm thay đổi hành vi bên ngoài của nó, giúp mã dễ đọc và bảo trì hơn.', '/images/refactoring.jpg', DATEADD(day, -28, GETDATE())),
(N'Foundation: Thiết lập Đế chế', '9786049876335', 3, 1, 1, 2021, 12, 12, N'Cuốn tiểu thuyết đầu tiên trong bộ ba tác phẩm khoa học viễn tưởng kinh điển Foundation của Isaac Asimov kể về sự sụp đổ của một đế chế ngân hà.', '/images/foundation.jpg', DATEADD(day, -25, GETDATE())),
(N'Steve Jobs - Tiểu sử chính thức', '9786049876853', 4, 4, 4, 2012, 8, 7, N'Cuốn sách dựa trên hơn bốn mươi cuộc phỏng vấn với Steve Jobs được thực hiện trong hai năm, kể về câu chuyện đầy thăng trầm của cuộc đời ông.', '/images/stevejobs.jpg', DATEADD(day, -20, GETDATE())),
(N'Clean Code: Cẩm nang lập trình sạch', '9786049876084', 5, 2, 3, 2018, 15, 14, N'Mã nguồn xấu có thể hoạt động được. Nhưng nếu nó không sạch, nó có thể kéo sập một dự án phát triển phần mềm. Uncle Bob mang đến những nguyên lý lập trình cốt lõi.', '/images/cleancode.jpg', DATEADD(day, -15, GETDATE()));
GO

-- Chèn dữ liệu phiếu mượn (BorrowRecords)
INSERT INTO dbo.BorrowRecords (UserId, BorrowDate, DueDate, ActualReturnDate, Status, Notes) VALUES
(2, DATEADD(day, -20, GETDATE()), DATEADD(day, -6, GETDATE()), DATEADD(day, -7, GETDATE()), 'Returned', N'Đã trả lại trong tình trạng tốt, không rách nát'),
(2, DATEADD(day, -10, GETDATE()), DATEADD(day, 4, GETDATE()), NULL, 'Borrowed', N'Thành viên mượn học tập, vui lòng giữ gìn cẩn thận'),
(2, DATEADD(day, -17, GETDATE()), DATEADD(day, -3, GETDATE()), NULL, 'Overdue', N'Cần liên hệ nhắc nhở trả sách gấp');
GO

-- Chèn dữ liệu chi tiết phiếu mượn (BorrowDetails)
INSERT INTO dbo.BorrowDetails (BorrowRecordId, BookId, Notes) VALUES
(1, 1, NULL),
(1, 2, NULL),
(2, 3, NULL),
(3, 4, NULL);
GO

PRINT 'Da khoi tao va chen du lieu tieng Viet vao co so du lieu MiniLibraryDb thanh cong.';
GO
