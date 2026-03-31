# FoodForum Solution

FoodForum là ứng dụng web cho phép người dùng đăng bài viết, bình luận và tương tác nội dung liên quan đến ẩm thực. Hệ thống được xây dựng theo mô hình nhiều tầng nhằm tách biệt rõ ràng giữa giao diện, nghiệp vụ và truy cập dữ liệu.

## Công nghệ sử dụng

- ASP.NET Core MVC  
- Entity Framework Core  
- SQL Server  
- HTML, CSS, JavaScript  

## Cấu trúc dự án

FoodForum_solutionDACN/
- BusinessObject/        Chứa entity và model nghiệp vụ  
- DataAccess/            Xử lý truy cập dữ liệu và làm việc với database  
- FoodForum_Web/         Giao diện, controller và view  
- FoodForum_Solution.sln  

## Kiến trúc hệ thống

Dự án được tổ chức theo mô hình nhiều tầng:

- BusinessObject: Định nghĩa các đối tượng và model  
- DataAccess: Xử lý truy vấn và tương tác với database  
- Web Layer: Xử lý request, điều hướng và hiển thị dữ liệu  

Kiến trúc này giúp hệ thống dễ bảo trì, mở rộng và tách biệt trách nhiệm giữa các thành phần.

## Chức năng chính

- Đăng ký và đăng nhập người dùng  
- Tạo và quản lý bài viết  
- Bình luận và tương tác giữa người dùng  
- Hiển thị danh sách bài viết và nội dung chi tiết  
- Quản lý dữ liệu thông qua Entity Framework Core  

## Hướng dẫn chạy dự án

### Yêu cầu

- Visual Studio  
- SQL Server  
- .NET SDK  

### Các bước thực hiện

1. Clone repository:
2. Mở file solution:

3. Cấu hình chuỗi kết nối trong file cấu hình (nếu cần)

4. Cập nhật database:
- Sử dụng Entity Framework Core migration (nếu có)

5. Build và chạy project bằng Visual Studio

## Điểm nổi bật kỹ thuật

- Áp dụng mô hình nhiều tầng (multi-layer architecture)  
- Tách biệt rõ ràng giữa UI, business logic và data access  
- Sử dụng Entity Framework Core để quản lý dữ liệu  
- Tổ chức code rõ ràng, dễ mở rộng và bảo trì  

## Kết quả

Xây dựng hoàn chỉnh ứng dụng web cho phép người dùng đăng bài, bình luận và tương tác nội dung; hệ thống hoạt động ổn định và dễ dàng mở rộng thêm tính năng.

## Repository

https://github.com/hwang2501/FoodForum_solutionDACN

## Tác giả

Huỳnh Thanh Hoàng
