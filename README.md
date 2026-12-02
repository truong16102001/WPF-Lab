# WPF-Lab

Bài lab WPF trên .NET 8 để thực hành tìm kiếm sản phẩm, ADO.NET và cách điều tra UI bị đứng hoặc deadlock.

## Chạy project

Mở `WPF-Lab.sln` trong Visual Studio trên Windows, chọn `SearchLab` và bấm **F5**. Giai đoạn hiện tại dùng dữ liệu mẫu trong C#.

## Các giai đoạn

| Giai đoạn | Implement | Tự kiểm tra |
| --- | --- | --- |
| **1. WPF + dữ liệu trong bộ nhớ** ✅ | Tạo màn hình XAML → tạo `Product` và dữ liệu mẫu → gọi `InitializeComponent()` → gán `ItemsSource` → lọc bằng LINQ trong sự kiện click. | Ô trống hiện 3 dòng, `CHUỘT` hiện 1 dòng, `abc` hiện 0 dòng. Xóa từ khóa rồi tìm lại phải hiện đủ 3 dòng. |
| **2. SQL Server + ADO.NET** | Tạo database test và bảng `Product` → viết truy vấn có tham số → đọc bằng `ExecuteReader()` → đưa kết quả lên lưới. | Dùng lại các ca test của giai đoạn 1. Kiểm tra connection và reader được giải phóng sau khi đọc. |
| **3. Search chậm và UI bị chặn** | Giữ khóa trong SQL Server test → gọi truy vấn đồng bộ → xem UI thread bằng Break All → đổi sang `await ExecuteReaderAsync()`. | Khi SQL còn chờ, giao diện vẫn phản hồi ở bản async. Nhả khóa thì lưới hiện kết quả. |
| **4. UI deadlock** | Tái hiện `.Result` và cặp `.Wait()` + `Dispatcher.Invoke()` → kiểm tra bên nào đang chờ → sửa bằng `await`. | Nhả khóa SQL mà bản lỗi vẫn đứng. Bản sửa phản hồi trong lúc chờ và cập nhật lưới khi truy vấn xong. |

Khi luyện một lỗi, ghi lại **hiện tượng → bằng chứng → nguyên nhân → cách sửa → kết quả sau khi sửa**.
