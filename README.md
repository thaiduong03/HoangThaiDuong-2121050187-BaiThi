# Quản lý chuẩn đầu ra ngoại ngữ - HUMG

Ứng dụng ASP.NET Core MVC trên .NET 10 để quản lý hồ sơ chuẩn đầu ra ngoại ngữ của sinh viên Trường Đại học Mỏ - Địa chất.

## Chức năng

- Thêm, xem danh sách, sửa và xóa hồ sơ sinh viên bằng Bootstrap Modal và Ajax.
- Kiểm tra dữ liệu ở server và client; mã sinh viên gồm đúng 10 chữ số và không được trùng.
- Tìm kiếm nhanh theo mã, họ tên, lớp, khóa, ngành, ngoại ngữ và chứng chỉ.
- Theo dõi điểm thi, điểm chuẩn, ngày thi và trạng thái đạt chuẩn.
- Dữ liệu được lưu trong SQLite tại `App_Data/foreign-language.db`.

## Chạy ứng dụng

Yêu cầu .NET 10 SDK.

```powershell
dotnet restore
dotnet run
```

Ứng dụng tự tạo thư mục `App_Data` và cơ sở dữ liệu khi khởi động lần đầu. File cơ sở dữ liệu được loại khỏi Git.

## Ghi chú dữ liệu

Điểm và điểm chuẩn dùng thang điểm linh hoạt từ 0 đến 1000 để hỗ trợ các kỳ thi như TOEIC, IELTS và VSTEP. Trạng thái đạt được tính tự động khi điểm thi lớn hơn hoặc bằng điểm chuẩn đã nhập.
