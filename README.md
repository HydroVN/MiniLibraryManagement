# Website Quản lý Thư viện Mini (Mini Library Management)

Website Quản lý Thư viện Mini được xây dựng bằng **ASP.NET Core MVC (.NET 10)** kết hợp **Microsoft SQL Server** và **Entity Framework Core**. Dự án được thiết kế theo **kiến trúc 3 lớp (3-Layer Architecture)** chuẩn mực để đảm bảo tính dễ bảo trì, mở rộng và bảo mật tốt nhất.

Dự án hỗ trợ đầy đủ giao diện **Tiếng Việt**, chủ đề **Light Mode** hiện đại kết hợp với các thành phần nền tối cao cấp (Navbar, Sidebar, Footer) cho độ tương phản sắc nét nhất.

---

## 🚀 Tính năng chính

### 1. Hệ thống Xác thực & Phân quyền (ASP.NET Identity)
* **Đăng ký thành viên**: Họ tên, Username, Email, Mật khẩu (đã mã hóa hash tự động).
* **Đăng nhập hệ thống**: Đăng nhập bằng tài khoản hoặc email, chức năng "Ghi nhớ đăng nhập", khóa tài khoản sau nhiều lần đăng nhập sai.
* **Phân quyền vai trò (Role-based Authorization)**: Tách biệt rõ ràng vai trò **Thủ thư (Admin)** và **Độc giả (User)**.

### 2. Phân hệ Độc giả (Public Website)
* **Trang chủ**: Banner giới thiệu sách, danh sách sách mới nhất, sách mượn nhiều nhất và thống kê nhanh của thư viện.
* **Danh mục sách**: Tìm kiếm sách theo từ khóa, lọc theo Thể loại, Tác giả, Nhà xuất bản; phân trang và sắp xếp (mới nhất, theo bảng chữ cái A-Z...).
* **Chi tiết sách**: Xem thông tin chi tiết, trạng thái tồn kho ("Sẵn có" hoặc "Tạm hết"), và số lượng khả dụng.
* **Trang cá nhân độc giả**: Cập nhật thông tin cá nhân, thay đổi mật khẩu và xem chi tiết lịch sử mượn trả sách cá nhân.

### 3. Phân hệ Thủ thư (Admin Area - `/Admin`)
* **Trang tổng quan (Dashboard)**: Biểu đồ thống kê số lượng sách theo thể loại và tỉ lệ trạng thái phiếu mượn.
* **Quản lý Sách (CRUD)**: Thêm sách mới, tải ảnh bìa, cập nhật thông tin và điều chỉnh số lượng.
* **Quản lý Danh mục/Tác giả/Nhà xuất bản (CRUD)**: Quản lý toàn bộ thông tin hỗ trợ cho danh mục sách.
* **Quản lý Độc giả**: Xem danh sách thành viên, khóa/mở khóa tài khoản độc giả vi phạm nội quy.
* **Quản lý Mượn trả sách**: Lập phiếu mượn mới cho độc giả, ghi nhận trả sách, tính toán tự động số ngày quá hạn.

---

## 📂 Kiến trúc mã nguồn 3 Lớp (3-Layer Architecture)

Mã nguồn được phân tách rõ ràng thành các lớp sau:
1. **Lớp dữ liệu và Thực thể (Presentation & Domain Models)**:
   * [Models](file:///d:/CongNghePhanMem/MiniLibraryManagement/MiniLibraryManagement/Models): Định nghĩa các thực thể `Book`, `BorrowRecord`, `ApplicationUser`... và các ViewModels chứa ràng buộc kiểm tra (Validation).
   * [Data](file:///d:/CongNghePhanMem/MiniLibraryManagement/MiniLibraryManagement/Data): Chứa `LibraryDbContext` (Cấu hình ánh xạ Fluent API và đổi tên bảng Identity tiếng Việt) và `DbInitializer` để tự động seed dữ liệu mẫu tiếng Việt.
2. **Lớp truy xuất dữ liệu (Data Access Layer - DAL)**:
   * [Repositories](file:///d:/CongNghePhanMem/MiniLibraryManagement/MiniLibraryManagement/Repositories): Sử dụng mẫu thiết kế **Generic Repository** và **Unit of Work** để quản lý giao dịch CSDL tối ưu nhất.
3. **Lớp nghiệp vụ (Business Logic Layer - BLL)**:
   * [Services](file:///d:/CongNghePhanMem/MiniLibraryManagement/MiniLibraryManagement/Services): Chứa logic kiểm tra tồn kho, ràng buộc mượn trùng lặp sách, khóa tài khoản độc giả và tính số ngày trễ hẹn trả sách.

---

## 🔑 Tài khoản thử nghiệm (Được Seed sẵn)

Hệ thống sẽ tự động khởi tạo dữ liệu mẫu khi chạy lần đầu:

| Tên đăng nhập | Mật khẩu mặc định | Quyền truy cập |
| :--- | :--- | :--- |
| **admin** | `AdminPassword123!` | **Admin** (Thủ thư, truy cập được trang quản trị `/Admin`) |
| **user** | `UserPassword123!` | **User** (Độc giả thông thường) |

---

## 🛠️ Hướng dẫn cài đặt và chạy local

### 1. Yêu cầu hệ thống
* Cài đặt **.NET SDK 10.0** trở lên.
* Cài đặt **Microsoft SQL Server** (LocalDB hoặc SQL Server Express/Enterprise).

### 2. Cấu hình Chuỗi kết nối (Connection String)
Mở tệp `appsettings.json` tại thư mục gốc và điều chỉnh chuỗi kết nối SQL Server cho phù hợp với máy của bạn:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=MiniLibraryDb;Trusted_Connection=True;MultipleActiveResultSets=true"
}
```

### 3. Cài đặt Cơ sở dữ liệu (Có 2 cách chọn)

#### Cách 1: Tự động khởi tạo qua Entity Framework (Khuyên dùng)
Chỉ cần chạy ứng dụng lần đầu bằng lệnh `dotnet run`. Hệ thống sẽ tự kiểm tra, tạo cơ sở dữ liệu `MiniLibraryDb` và tự động nạp toàn bộ bảng biểu và dữ liệu mẫu tiếng Việt.

#### Cách 2: Triển khai thủ công bằng tệp SQL Script
Nếu bạn muốn tạo cơ sở dữ liệu trước trên SQL Server độc lập:
1. Mở SQL Server Management Studio (SSMS) và kết nối tới máy chủ SQL của bạn.
2. Mở tệp kịch bản [LibraryDbScript.sql](file:///d:/CongNghePhanMem/MiniLibraryManagement/MiniLibraryManagement/LibraryDbScript.sql).
3. Nhấp nút **Execute (F5)** để thực thi. Kịch bản sẽ tạo cơ sở dữ liệu và ghi dữ liệu mẫu tiếng Việt vào các bảng.

### 4. Các lệnh khởi chạy ứng dụng
Mở terminal/cmd tại thư mục gốc của dự án:

```bash
# Khôi phục các gói NuGet
dotnet restore

# Biên dịch dự án
dotnet build

# Chạy ứng dụng
dotnet run
```

Sau khi chạy lệnh `dotnet run`, ứng dụng sẽ khả dụng trên trình duyệt qua các cổng mặc định:
* HTTP: `http://localhost:5000`
* HTTPS: `https://localhost:5001`

---

## 🌳 Chiến lược quản lý phân nhánh Git (Branching Strategy)

Dự án áp dụng quy trình quản lý phân nhánh Git chuyên nghiệp nhằm đảm bảo mã nguồn nhánh `main` luôn ổn định:
1. Nhánh **`main`**: Chỉ chứa phiên bản phát hành ổn định, không commit trực tiếp mã nguồn tính năng lên nhánh này.
2. Nhánh tính năng (**Feature Branches**): Các nhà phát triển tạo nhánh riêng từ `main` để làm việc:
   * `feature/manage-books`: Quản lý danh mục sách, thể loại, tác giả, cấu hình CSDL.
   * `feature/borrow-ticket`: Quản lý lập phiếu mượn, nhận trả sách, xử lý quá hạn.
3. **Pull Request (PR) & Merge**: Sau khi kiểm tra hoàn tất trên nhánh tính năng, một PR được khởi tạo để xem xét mã nguồn trước khi merge ngược lại vào nhánh `main`.
