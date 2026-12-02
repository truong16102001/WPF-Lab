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
