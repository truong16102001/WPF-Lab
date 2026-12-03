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

## 3. Search chậm và UI bị chặn

### 3.1. Tái hiện với Search đồng bộ

1. Tạo hàm `Search()` dùng `ExecuteReader()` và gọi trực tiếp từ nút **Tìm**. Dùng `WITH (READCOMMITTEDLOCK)` trong câu `SELECT` để truy vấn phải chờ nếu bảng đang bị khóa độc quyền.
2. Trong SSMS, bôi đen và chạy **chỉ phần A**. Khi thấy `TransactionDangMo = 1`, giữ nguyên tab.

```sql
-- PHẦN A: Giữ khóa
USE SearchLabDb;
SET LOCK_TIMEOUT 3000;

BEGIN TRY
    BEGIN TRANSACTION;

    SELECT TOP (1) Id
    FROM dbo.Product WITH (TABLOCKX, HOLDLOCK);

    SELECT @@TRANCOUNT AS TransactionDangMo;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    THROW;
END CATCH;

-- PHẦN B: Nhả khóa. Chưa chạy phần này.
IF @@TRANCOUNT > 0 ROLLBACK;
SELECT @@TRANCOUNT AS TransactionDangMo;
```

3. Chạy app, nhập `chuot` và bấm **Tìm**. Thử gõ vào ô tìm. UI đứng vì `ExecuteReader()` chặn UI thread trong lúc SQL chờ khóa. Có thể dùng **Debug → Break All → Call Stack** để xem vị trí đang chờ, rồi bấm **Continue**.
4. Sau vài giây, quay về **đúng tab SSMS** và chạy **chỉ phần B**. Khi `TransactionDangMo = 0`, khóa được nhả. Nếu truy vấn chưa timeout, lưới hiện kết quả và UI phản hồi lại mà không cần bấm **Tìm** lần nữa.

### 3.2. Chuyển Search sang async/await

Tạo `SearchAsync()` với `OpenAsync()`, `ExecuteReaderAsync()` và `ReadAsync()`. Trong `Search_Click`, dùng `await`, hiện **Đang tìm…** và mở lại nút **Tìm** trong `finally`.

Thử giữ khóa lần nữa. Trong lúc SQL còn chờ, vẫn gõ được vào ô tìm hoặc kéo cửa sổ. Sau khi `ROLLBACK`, lưới hiện kết quả theo từ khóa lúc bấm **Tìm**. `await` giúp UI phản hồi trong lúc chờ, còn SQL vẫn đợi khóa được nhả.
