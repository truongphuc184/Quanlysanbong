# ĐỒ ÁN ĐẶC TẢ PHẦN MỀM: HỆ THỐNG QUẢN LÝ SÂN BÓNG
**Công nghệ:** C# Windows Forms (.NET 8/9, Visual Studio 2026) kết nối MySQL Server qua thư viện `MySqlConnector`.

---

## 1. CẤU TRÚC DỰ ÁN (KIẾN TRÚC 3 TẦNG CHUẨN)
```
QuanLySanBong/
├── Database/
│   └── QuanLySanBong.sql          # Script tạo 11 bảng CSDL, khóa UID, FK, Check & dữ liệu mẫu
├── Models/                        # Các lớp thực thể theo đúng sơ đồ lớp đặc tả phần mềm
│   ├── LoaiSan.cs                 # themLoai, suaLoai, xoaLoai
│   ├── San.cs                     # capNhat, timSanTrong
│   ├── TaiKhoan.cs                # Abstract TaiKhoan, kế thừa KhachHang & NhanVien
│   ├── BangGia.cs                 # capNhatGia, layGia
│   ├── SanCa.cs                   # kiemTraTrong, capNhatTrangThai
│   ├── DichVu.cs                  # capNhat
│   ├── ChiTietDangKy.cs           # thanhTien = SoLuong * DonGia
│   ├── DangKy.cs                  # themDichVu, huy, tinhTien, tinhConLai
│   ├── HoaDon.cs                  # tinhTongTien, inHoaDon
│   └── CaTruc.cs                  # Ca (taoCa), CaTruc (phanCong)
├── DAL/                           # Data Access Layer (Truy vấn & Quản lý Transaction)
│   ├── DatabaseHelper.cs          # Kết nối, ExecuteNonQuery, ExecuteScalar, ExecuteDataTable
│   ├── LoaiSanDAL.cs              # Truy xuất Loại sân
│   ├── SanDAL.cs                  # Thêm, sửa, xóa, tìm kiếm Sân & kiểm tra toàn vẹn tham chiếu
│   ├── BangGiaDAL.cs              # Truy xuất Bảng giá theo thứ & ca
│   ├── SanCaDAL.cs                # Lọc ca trống, tự động đảm bảo slot ca theo ngày
│   ├── TaiKhoanDAL.cs             # Lọc Khách hàng ('KH') và Nhân viên ('NV')
│   ├── DichVuDAL.cs               # Lấy danh sách Dịch vụ
│   └── DangKyDAL.cs               # Xử lý MySqlTransaction, SELECT FOR UPDATE chống trùng lịch
├── BLL/                           # Business Logic Layer (Kiểm tra nghiệp vụ & điều phối)
│   ├── QuanLySanBLL.cs            # Kiểm tra UID, tên trùng, ràng buộc nghiệp vụ sân
│   └── DangKyBLL.cs              # Kiểm tra thời gian (NgayDangKy <= NgayDa), tiền cọc, transaction
├── GUI/                           # Giao diện người dùng Windows Forms
│   ├── frmMain.cs                 # Form Menu chính điều hướng
│   ├── frmQuanLySan.cs            # MODULE 1: Form cập nhật dữ liệu vào MỘT BẢNG (San)
│   ├── frmDangKySan.cs            # MODULE 2: Form cập nhật NHIỀU BẢNG Master - Detail
│   └── frmConfigDb.cs             # Hộp thoại cấu hình và test kết nối MySQL
├── QuanLySanBong.csproj           # Cấu hình project .NET WinForms + MySqlConnector
├── QuanLySanBong.sln              # Solution Visual Studio tiêu chuẩn
└── QuanLySanBong.slnx             # Solution Visual Studio 2026 hiện đại
```

---

## 2. CƠ SỞ DỮ LIỆU VẬT LÝ MYSQL (11 BẢNG)
Database: `QuanLySanBong` (Character Set: `utf8mb4`, Collation: `utf8mb4_unicode_ci`)

1. **`LoaiSan`**: `MaLoai` (PK), `TenLoai`, `MoTa`.
2. **`San`**: `ID` (AutoIncrement PK), `MaSan` (UNIQUE), `TenSan` (UNIQUE), `NgayHoatDong` (DATE), `HinhAnh` (LONGBLOB), `GhiChu` (TEXT), `TinhTrang` (DEFAULT 'Đang hoạt động'), `MaLoai` (FK -> LoaiSan).
3. **`BangGia`**: UID kép `(MaLoai, Thu, Buoi, Ca)` (PK), `GioBatDau`, `GioKetThuc`, `Gia` (>= 0), CHECK `Thu BETWEEN 2 AND 8`, CHECK `Buoi IN ('Sáng', 'Chiều', 'Tối')`, CHECK `Ca >= 1`.
4. **`SanCa`**: UID kép `(MaSan, Ngay, STT)` (PK), `MaLoai, Thu, Buoi, Ca` (FK -> BangGia), `TrangThai` (DEFAULT 'Trống', CHECK IN ('Trống', 'Đã đặt', 'Đã xác nhận', 'Đã sử dụng')).
5. **`TaiKhoan`**: `MaTK` (PK), `TenDangNhap` (UNIQUE), `MatKhau`, `HoTen`, `SoDienThoai`, `Email`, CHECK `Loai IN ('NV', 'KH')`.
6. **`DangKy`**: UID kép `(MaTK_KH, STT)` (PK), `NgayDangKy`, `TienCoc` (>= 0), `GhiChu`, `MaSan, Ngay, STT_Ca` (FK -> SanCa), `MaTK_NV_XacNhan` (FK -> TaiKhoan), UNIQUE `(MaSan, Ngay, STT_Ca)` chống trùng lịch.
7. **`DichVu`**: `MaDV` (PK), `TenDV`, `DonGia` (>= 0), `DonViTinh`.
8. **`ChiTietDangKy`**: UID kép `(MaTK_KH, STT_DK, MaDV)` (PK), `SoLuong` (> 0), `DonGia` (>= 0), FK -> DangKy (ON DELETE CASCADE), FK -> DichVu.
9. **`HoaDon`**: UID kép `(MaTK_NV, STT)` (PK), `NgayLap`, `HinhThucTT` (CHECK IN ('Tiền mặt', 'Chuyển khoản')), `MaTK_KH, STT_DK` (FK -> DangKy).
10. **`Ca`**: UID kép `(Ngay, Ca)` (PK).
11. **`CaTruc`**: UID kép `(MaTK_NV, Ngay, Ca)` (PK), `GhiChu` (FK -> TaiKhoan, FK -> Ca ON DELETE CASCADE).

---

## 3. HƯỚNG DẪN CHẠY VÀ THỬ NGHIỆM TRÊN VISUAL STUDIO 2026

### Bước 1: Khởi tạo Cơ sở dữ liệu MySQL
1. Mở **MySQL Workbench**, **phpMyAdmin** (XAMPP/WAMP) hoặc **Navicat**.
2. Mở file [Database/QuanLySanBong.sql](file:///c:/Users/Admin/Downloads/Quanlysanbong/Database/QuanLySanBong.sql) và nhấn **Execute (Chạy)**.
3. Database `QuanLySanBong` sẽ được tạo hoàn chỉnh kèm đầy đủ dữ liệu mẫu cho cả 11 bảng.

### Bước 2: Mở và chạy trên Visual Studio 2026
1. Nhấp đúp vào file `QuanLySanBong.sln` hoặc `QuanLySanBong.slnx` để mở trong Visual Studio 2026.
2. Kiểm tra thông số kết nối MySQL (Mặc định: `localhost`, Port `3306`, User `root`, Password để trống):
   - Nếu mật khẩu MySQL của bạn khác, trên menu chính của chương trình, bấm **"⚙ Thiết Lập Kết Nối MySQL Server"** để đổi và bấm **"Kiểm tra kết nối"** -> **"Lưu cấu hình"**.
3. Bấm **F5** (hoặc nút **Start**) để khởi chạy chương trình.

### Bước 3: Thử nghiệm 2 Module nghiệp vụ bắt buộc

#### MODULE 1: Quản lý Sân bóng (Cập nhật 1 bảng)
- **Thêm mới:** Bấm "Thêm mới", nhập `MaSan` (bắt buộc, tự kiểm tra trùng UNIQUE), `TenSan`, chọn Loại sân, ngày hoạt động, tình trạng mặc định tự điền `"Đang hoạt động"`.
- **Hình ảnh BLOB:** Bấm nút `"Chọn ảnh..."` chọn ảnh `.jpg/.png` bất kỳ. Ảnh sẽ hiển thị trên `PictureBox` và được chuyển đổi thành mảng `byte[]` lưu vào cột `LONGBLOB` của MySQL.
- **Cập nhật:** Nhấp vào 1 dòng trên lưới, sửa thông tin hoặc chọn ảnh mới, bấm `"Cập nhật (Update)"`.
- **Ràng buộc toàn vẹn khi Xóa:** Chọn sân đã có lịch trong `SanCa` hoặc `DangKy` (VD: `SAN01` hoặc `SAN02`), bấm `"Xóa (Delete)"`. Hệ thống sẽ bắt lỗi và ngăn chặn, hiển thị thông báo thân thiện.

#### MODULE 2: Lập & Cập nhật Phiếu Đăng Ký Sân (Master - Detail)
- **Cửa sổ Master (Bảng DangKy):**
  - Chọn Khách hàng (hệ thống tự lấy `MAX(STT) + 1` của khách đó).
  - Chọn Loại sân & Ngày đá -> `ComboBox Sân Ca` tự động nạp các ca còn **'Trống'** (hiển thị Tên sân + Khung giờ + Giá thuê).
  - Bảng tổng hợp chi phí cập nhật real-time: Tiền thuê sân, Tiền dịch vụ, Tổng chi phí, Tiền cọc và Số tiền còn lại phải thanh toán.
- **Cửa sổ Detail (Bảng ChiTietDangKy):**
  - Chọn dịch vụ, hiển thị đơn giá, chọn số lượng (> 0), bấm `"+ Thêm dịch vụ"`.
  - Nếu chọn trùng dịch vụ đã có trên lưới -> tự động **cộng dồn số lượng**.
  - Có các nút `"Cập nhật SL"`, `"Xóa dòng"`. Mỗi thao tác đều tự động cập nhật lại tổng tiền Master.
- **Lưu Phiếu Đăng Ký (MySqlTransaction):**
  - Bấm `"💾 Lưu Phiếu Đăng Ký"`.
  - Hệ thống mở transaction, thực hiện truy vấn khóa `SELECT TrangThai FROM SanCa ... FOR UPDATE` để đảm bảo không bị người khác tranh chấp đặt cùng lúc.
  - Ghi bản ghi vào `DangKy`, ghi toàn bộ các dòng vào `ChiTietDangKy`, và cập nhật `SanCa.TrangThai = 'Đã đặt'`.
- **Cập nhật & Hủy phiếu:**
  - Chuyển sang Tab `"Danh sách các phiếu đã đăng ký hiện có"`, nhấp đúp vào phiếu vừa tạo để nạp lại dữ liệu lên màn hình sửa.
  - Cho phép cập nhật lại tiền cọc, ghi chú, sửa dịch vụ đi kèm.
  - Cho phép `"✕ Hủy Phiếu Đăng Ký"`: Tự động kiểm tra nếu phiếu chưa lập `HoaDon` thì xóa phiếu và trả trạng thái `SanCa` về **'Trống'**.
