# Log thực hiện bài tập SV22T1020334

## Ngày 29/01/2026
- Tạo solution theo mô hình 3-layer
- Tạo các project:
  - SV22T1020334.Admin dạng ASP.NET Core MVC
  - SV22T1020334.Shop dạng ASP.NET Core MVC
  - SV22T1020334.BusinessLayers dạng Class library
  - SV22T1020334.DomainModels dạng Class library
  - SV22T1020334.Models dạng Class library

# Thiết kế layout cho SV22T1020334.Admin
- Sử dụng theme AdminLTE4
- Thiết kế file _Layout.cshtml
- Liên kết các chức năng dự kiến trên Layout(Header,SideBar)

# Các Controller , Action dự kiến cho các chức năng
## Account: Các chức năng liên quan đến tài khoản (cá nhân)
- Account/Login
- Account/Logout
- Account/ChangePassword

## Supplier: Các chức năng quản lý nhà cung cấp
- Supplier/Index
	- Hiển thị danh sách nhà cung cấp dưới dạng bảng , có phân trang
	- Tìm kiếm nhà cung cấp theo tên
	- Điều hướng đến các chức năng bổ sung , cập nhật , 
- Supplier/Create
- Supplier/Edit{id}
- Supplier/Delete{id}

## Customer:
- Customer/Index
- Customer/Create
- Customer/Edit{id}
- Customer/Delete{id}
- Customer/ChangePassword/{id}

## Shipper:
- Shipper/Index
- Shipper/Create
- Shipper/Edit{id}
- Shipper/Delete{id} 


## Employee:
- Employee/Index
- Employee/Create
- Employee/Edit{id}
- Employee/Delete{id}
- Employee/ChangePassword/{id}
- Employee/ChangeRole{id}

## Category:
- Category/Index
- Category/Create
- Category/Edit{id}
- Category/Delete{id}

## Product:
- Product/Index
- Product/Detail/{id}
- Product/Create
- Product/Edit{id}
- Product/Delete{id}
- Product/ListAttribute/{id}
- Product/AddAttribute/{id}
- Product/EditAttribute/{id}?attributeId={attributeId}
- Product/Delete/Attribute/{id}?attributeId={attributeId}
- Product/ListPhoto/{id}
- 

## Order:



-DATALAYER:
- Với các dữ liệu như supplier , customer, shipper , employee , category:
	- tìm kiếm , lấy dữ liệu phân trang:
		+ đầu vào như nhau: Page? PageSize? SearchValue?
		+ Đầu ra khác nhau kiểu dữ liệu



- cài đặt package NewtonSoft.Json cho Admin
- tạo thư mục AppCpdes trong Admin
- Coppy file ApplicationContext.cs vào thư mục AppCodes( chú ý sửa namespace)
- Bổ sung lớp DictionaryDataService cho BusinessLayers

Khi action truyền dữ liệu về cho view:
- phải biết được kiểu của dữ liệu mầ Action truyền cho View là gì?
- Trong view phải khai báo kiểu dữ liệu nhận được từ Action , bằng lệnh :
		@model Kiểu_dữ_liệu
- Trong view , dữ liệu do Action truyền ra được lưu trong thuộc tính có tên là Model



Cơ chế chung (đăng nhập , kiểm tra quyền)
-Người sử dung cung cấp thông tin để kiểm tra xem có được phép truy cập không ? (username+password/vân tay/khuôn mặt)
-Hệ thống kiểm tra xem có hợp lệ không?
-Hệ thống kiểm tra xem có hợp lê không ? Nếu hợp lệ thì cấp cho Client một chứng nhận (principal).
Client lưu giữ dưới dạng Cookie(chuỗi mã hóa)
-Client "xuất trình"chứng nhận (cookie) cho Server mỗi khi thực hiện request(nằm trong header của lời gọi)
-Server dựa vào cookie để kiểm tra xem người dùng có được phép sử dụng chức năng hay không?
Hai thao tác:
- Authentication
- Authorization

Trong View hoặc trong các Action ( của Controller), thông qua thuộc tính User để : lấy được principal (giấy chứng nhận) 
của người dùng đã đăng nhập , kiểm tra xem đã đăng nhập hay chưa


Đơn hàng :
new (->accept, reject)->shipping -> completed