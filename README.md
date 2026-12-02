# WPF-Lab

## 1. WPF + dữ liệu trong bộ nhớ

### 1.1. Tạo project WPF

Trong Visual Studio, tạo project `SearchLab` từ template **WPF Application (C#)**, chọn **.NET 8** và bấm **F5** để kiểm tra cửa sổ mặc định.

### 1.2. Tạo giao diện XAML

Trong [MainWindow.xaml](SearchLab/MainWindow.xaml), thêm ô nhập từ khóa, nút **Tìm**, dòng trạng thái và `DataGrid`. Chạy thử để kiểm tra bố cục và thấy lưới trống.

### 1.3. Tạo model và hiển thị dữ liệu

Tạo lớp [Product](SearchLab/Product.cs) với bốn thuộc tính `Id`, `Name`, `Price` và `Stock`. Trong [MainWindow.xaml.cs](SearchLab/MainWindow.xaml.cs), tạo danh sách ba sản phẩm mẫu. Gọi `InitializeComponent()` trước khi gán danh sách vào `ProductsGrid.ItemsSource`. 

### 1.4. Xử lý nút Tìm

Gắn sự kiện `Search_Click`. Đọc từ khóa bằng `Trim()`, lọc danh sách gốc bằng LINQ theo tên sản phẩm và bỏ qua khác biệt hoa thường. Gán kết quả vào `ItemsSource` và cập nhật số dòng trên giao diện.

### 1.5. Tự kiểm tra
Chạy thử và kiểm tra

## 2. SQL Server + ADO.NET

### 2.1. Tạo database và kết nối

Tạo `SearchLabDb` và bảng `dbo.Product` gồm `Id INT IDENTITY` làm khóa chính, `Name NVARCHAR(100)`, `Price DECIMAL(18,2)` và `Stock INT`. Thêm dữ liệu mẫu, cài `Microsoft.Data.SqlClient` và đặt đúng tên server trong chuỗi kết nối ở `MainWindow.xaml.cs`.

### 2.2. Tìm sản phẩm bằng ExecuteReader

`Search()` truyền từ khóa bằng `SqlParameter`, rồi gọi `ExecuteReader()` và `Read()` để đọc từng dòng vào `List<Product>`. Ô tìm trống trả về tất cả. Tìm theo tên bỏ qua khác biệt hoa thường và dấu.
Tìm có dấu và không dấu luôn

### 2.3. Đếm sản phẩm bằng ExecuteScalar

`CountProducts()` dùng `ExecuteScalar()` để lấy cột đầu tiên của dòng đầu tiên. Nút **Đếm tất cả** hiển thị kết quả `SELECT COUNT(*)` của cả bảng.

### 2.4. Tạo sản phẩm bằng ExecuteNonQuery

Kiểm tra tên, giá và tồn kho trên form rồi gọi `CreateProduct()`. `ExecuteNonQuery()` trả về số dòng đã thêm. SQL Server tự cấp `Id` qua `IDENTITY`. Thêm thành công thì tải lại lưới theo từ khóa hiện tại.

### 2.5. Vòng đời kết nối

`Open()` mở kết nối trước khi chạy SQL. `Dispose()` giải phóng tài nguyên. `using var` tự gọi `Dispose()` để trả kết nối về connectionpool khi ra khỏi phạm vi hàm, kể cả khi có lỗi. 
Trong `Search()`, sau khi đọc hết dữ liệu, tài nguyên được giải phóng theo thứ tự reader → command → connection.
