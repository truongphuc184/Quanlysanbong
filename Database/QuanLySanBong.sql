-- ====================================================================
-- HỆ THỐNG QUẢN LÝ SÂN BÓNG - ĐỒ ÁN ĐẶC TẢ PHẦN MỀM
-- HỆ QUẢN TRỊ CƠ SỞ DỮ LIỆU: MYSQL SERVER (utf8mb4)
-- BẢN QUYỀN THIẾT KẾ: C# WINFORMS & MYSQLCONNECTOR
-- ====================================================================

CREATE DATABASE IF NOT EXISTS `QuanLySanBong` CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE `QuanLySanBong`;

-- Tắt kiểm tra khóa ngoại để khởi tạo lại sạch sẽ nếu cần
SET FOREIGN_KEY_CHECKS = 0;

DROP TABLE IF EXISTS `ChiTietDangKy`;
DROP TABLE IF EXISTS `HoaDon`;
DROP TABLE IF EXISTS `DangKy`;
DROP TABLE IF EXISTS `SanCa`;
DROP TABLE IF EXISTS `BangGia`;
DROP TABLE IF EXISTS `San`;
DROP TABLE IF EXISTS `LoaiSan`;
DROP TABLE IF EXISTS `DichVu`;
DROP TABLE IF EXISTS `CaTruc`;
DROP TABLE IF EXISTS `Ca`;
DROP TABLE IF EXISTS `TaiKhoan`;

SET FOREIGN_KEY_CHECKS = 1;

-- ====================================================================
-- 1. BẢNG LoaiSan (UID: MaLoai VARCHAR(20) PK)
-- ====================================================================
CREATE TABLE `LoaiSan` (
    `MaLoai` VARCHAR(20) NOT NULL,
    `TenLoai` VARCHAR(100) NOT NULL,
    `MoTa` TEXT NULL,
    PRIMARY KEY (`MaLoai`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ====================================================================
-- 2. BẢNG San (Khóa tự tăng & UID duy nhất)
-- ====================================================================
CREATE TABLE `San` (
    `ID` INT AUTO_INCREMENT PRIMARY KEY,
    `MaSan` VARCHAR(20) NOT NULL UNIQUE,
    `TenSan` VARCHAR(100) NOT NULL UNIQUE,
    `NgayHoatDong` DATE NOT NULL,
    `HinhAnh` LONGBLOB NULL,
    `GhiChu` TEXT NULL,
    `TinhTrang` VARCHAR(30) NOT NULL DEFAULT 'Đang hoạt động',
    `MaLoai` VARCHAR(20) NOT NULL,
    CONSTRAINT `FK_San_LoaiSan` FOREIGN KEY (`MaLoai`) REFERENCES `LoaiSan`(`MaLoai`) ON DELETE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ====================================================================
-- 3. BẢNG BangGia (UID kép: MaLoai, Thu, Buoi, Ca PK)
-- ====================================================================
CREATE TABLE `BangGia` (
    `MaLoai` VARCHAR(20) NOT NULL,
    `Thu` INT NOT NULL,
    `Buoi` VARCHAR(20) NOT NULL,
    `Ca` INT NOT NULL,
    `GioBatDau` TIME NOT NULL,
    `GioKetThuc` TIME NULL,
    `Gia` DOUBLE NOT NULL,
    PRIMARY KEY (`MaLoai`, `Thu`, `Buoi`, `Ca`),
    CONSTRAINT `CK_BangGia_Thu` CHECK (`Thu` BETWEEN 2 AND 8),
    CONSTRAINT `CK_BangGia_Buoi` CHECK (`Buoi` IN ('Sáng', 'Chiều', 'Tối')),
    CONSTRAINT `CK_BangGia_Ca` CHECK (`Ca` >= 1),
    CONSTRAINT `CK_BangGia_Gia` CHECK (`Gia` >= 0),
    CONSTRAINT `FK_BangGia_LoaiSan` FOREIGN KEY (`MaLoai`) REFERENCES `LoaiSan`(`MaLoai`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ====================================================================
-- 4. BẢNG SanCa (UID kép: MaSan, Ngay, STT PK)
-- ====================================================================
CREATE TABLE `SanCa` (
    `MaSan` VARCHAR(20) NOT NULL,
    `Ngay` DATE NOT NULL,
    `STT` INT NOT NULL,
    `MaLoai` VARCHAR(20) NOT NULL,
    `Thu` INT NOT NULL,
    `Buoi` VARCHAR(20) NOT NULL,
    `Ca` INT NOT NULL,
    `TrangThai` VARCHAR(30) NOT NULL DEFAULT 'Trống',
    PRIMARY KEY (`MaSan`, `Ngay`, `STT`),
    CONSTRAINT `CK_SanCa_TrangThai` CHECK (`TrangThai` IN ('Trống', 'Đã đặt', 'Đã xác nhận', 'Đã sử dụng')),
    CONSTRAINT `FK_SanCa_San` FOREIGN KEY (`MaSan`) REFERENCES `San`(`MaSan`) ON DELETE CASCADE,
    CONSTRAINT `FK_SanCa_BangGia` FOREIGN KEY (`MaLoai`, `Thu`, `Buoi`, `Ca`) REFERENCES `BangGia`(`MaLoai`, `Thu`, `Buoi`, `Ca`) ON DELETE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ====================================================================
-- 5. BẢNG TaiKhoan (UID: MaTK VARCHAR(20) PK)
-- ====================================================================
CREATE TABLE `TaiKhoan` (
    `MaTK` VARCHAR(20) NOT NULL,
    `TenDangNhap` VARCHAR(50) NOT NULL UNIQUE,
    `MatKhau` VARCHAR(255) NOT NULL,
    `HoTen` VARCHAR(100) NOT NULL,
    `SoDienThoai` VARCHAR(15) NOT NULL,
    `Email` VARCHAR(100) NULL,
    `Loai` VARCHAR(5) NOT NULL,
    PRIMARY KEY (`MaTK`),
    CONSTRAINT `CK_TaiKhoan_Loai` CHECK (`Loai` IN ('NV', 'KH'))
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ====================================================================
-- 6. BẢNG DangKy (UID kép: MaTK_KH, STT PK)
-- ====================================================================
CREATE TABLE `DangKy` (
    `MaTK_KH` VARCHAR(20) NOT NULL,
    `STT` INT NOT NULL,
    `NgayDangKy` DATE NOT NULL,
    `TienCoc` DOUBLE NOT NULL DEFAULT 0,
    `GhiChu` TEXT NULL,
    `MaSan` VARCHAR(20) NOT NULL,
    `Ngay` DATE NOT NULL,
    `STT_Ca` INT NOT NULL,
    `MaTK_NV_XacNhan` VARCHAR(20) NULL,
    PRIMARY KEY (`MaTK_KH`, `STT`),
    CONSTRAINT `CK_DangKy_TienCoc` CHECK (`TienCoc` >= 0),
    CONSTRAINT `UQ_DangKy_SanCa` UNIQUE (`MaSan`, `Ngay`, `STT_Ca`),
    CONSTRAINT `FK_DangKy_TaiKhoan_KH` FOREIGN KEY (`MaTK_KH`) REFERENCES `TaiKhoan`(`MaTK`),
    CONSTRAINT `FK_DangKy_TaiKhoan_NV` FOREIGN KEY (`MaTK_NV_XacNhan`) REFERENCES `TaiKhoan`(`MaTK`),
    CONSTRAINT `FK_DangKy_SanCa` FOREIGN KEY (`MaSan`, `Ngay`, `STT_Ca`) REFERENCES `SanCa`(`MaSan`, `Ngay`, `STT`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ====================================================================
-- 7. BẢNG DichVu (UID: MaDV VARCHAR(20) PK)
-- ====================================================================
CREATE TABLE `DichVu` (
    `MaDV` VARCHAR(20) NOT NULL,
    `TenDV` VARCHAR(100) NOT NULL,
    `DonGia` DOUBLE NOT NULL,
    `DonViTinh` VARCHAR(30) NULL,
    PRIMARY KEY (`MaDV`),
    CONSTRAINT `CK_DichVu_DonGia` CHECK (`DonGia` >= 0)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ====================================================================
-- 8. BẢNG ChiTietDangKy (UID kép: MaTK_KH, STT_DK, MaDV PK)
-- ====================================================================
CREATE TABLE `ChiTietDangKy` (
    `MaTK_KH` VARCHAR(20) NOT NULL,
    `STT_DK` INT NOT NULL,
    `MaDV` VARCHAR(20) NOT NULL,
    `SoLuong` INT NOT NULL,
    `DonGia` DOUBLE NOT NULL,
    PRIMARY KEY (`MaTK_KH`, `STT_DK`, `MaDV`),
    CONSTRAINT `CK_ChiTietDangKy_SoLuong` CHECK (`SoLuong` > 0),
    CONSTRAINT `CK_ChiTietDangKy_DonGia` CHECK (`DonGia` >= 0),
    CONSTRAINT `FK_ChiTietDangKy_DangKy` FOREIGN KEY (`MaTK_KH`, `STT_DK`) REFERENCES `DangKy`(`MaTK_KH`, `STT`) ON DELETE CASCADE,
    CONSTRAINT `FK_ChiTietDangKy_DichVu` FOREIGN KEY (`MaDV`) REFERENCES `DichVu`(`MaDV`) ON DELETE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ====================================================================
-- 9. BẢNG HoaDon (UID kép: MaTK_NV, STT PK)
-- ====================================================================
CREATE TABLE `HoaDon` (
    `MaTK_NV` VARCHAR(20) NOT NULL,
    `STT` INT NOT NULL,
    `NgayLap` DATE NOT NULL,
    `HinhThucTT` VARCHAR(30) NOT NULL,
    `MaTK_KH` VARCHAR(20) NOT NULL,
    `STT_DK` INT NOT NULL,
    PRIMARY KEY (`MaTK_NV`, `STT`),
    CONSTRAINT `CK_HoaDon_HinhThucTT` CHECK (`HinhThucTT` IN ('Tiền mặt', 'Chuyển khoản')),
    CONSTRAINT `FK_HoaDon_TaiKhoan_NV` FOREIGN KEY (`MaTK_NV`) REFERENCES `TaiKhoan`(`MaTK`),
    CONSTRAINT `FK_HoaDon_DangKy` FOREIGN KEY (`MaTK_KH`, `STT_DK`) REFERENCES `DangKy`(`MaTK_KH`, `STT`) ON DELETE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ====================================================================
-- 10. BẢNG Ca & CaTruc (Quản lý ca trực nhân viên)
-- ====================================================================
CREATE TABLE `Ca` (
    `Ngay` DATE NOT NULL,
    `Ca` INT NOT NULL,
    PRIMARY KEY (`Ngay`, `Ca`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `CaTruc` (
    `MaTK_NV` VARCHAR(20) NOT NULL,
    `Ngay` DATE NOT NULL,
    `Ca` INT NOT NULL,
    `GhiChu` TEXT NULL,
    PRIMARY KEY (`MaTK_NV`, `Ngay`, `Ca`),
    CONSTRAINT `FK_CaTruc_TaiKhoan` FOREIGN KEY (`MaTK_NV`) REFERENCES `TaiKhoan`(`MaTK`),
    CONSTRAINT `FK_CaTruc_Ca` FOREIGN KEY (`Ngay`, `Ca`) REFERENCES `Ca`(`Ngay`, `Ca`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ====================================================================
-- 11. DỮ LIỆU MẪU (TEST DATA)
-- ====================================================================

-- 11.1 Dữ liệu LoaiSan
INSERT INTO `LoaiSan` (`MaLoai`, `TenLoai`, `MoTa`) VALUES
('LS01', 'Sân 5 người', 'Kích thước tiêu chuẩn mini 20m x 40m, mặt cỏ nhân tạo FIFA Quality Pro'),
('LS02', 'Sân 7 người', 'Kích thước tiêu chuẩn bán chuyên 30m x 50m, hệ thống đèn LED cao cấp');

-- 11.2 Dữ liệu San
INSERT INTO `San` (`ID`, `MaSan`, `TenSan`, `NgayHoatDong`, `HinhAnh`, `GhiChu`, `TinhTrang`, `MaLoai`) VALUES
(1, 'SAN01', 'Sân Số 1 (Sân 5A)', '2025-01-01', NULL, 'Gần cổng ra vào chính, có khán đài mini', 'Đang hoạt động', 'LS01'),
(2, 'SAN02', 'Sân Số 2 (Sân 5B)', '2025-01-15', NULL, 'Mặt cỏ mới thay tháng 01/2025, thoát nước tốt', 'Đang hoạt động', 'LS01'),
(3, 'SAN03', 'Sân Số 3 (Sân 7A)', '2025-02-01', NULL, 'Sân rộng, phù hợp giải đấu phong trào', 'Đang hoạt động', 'LS02');

-- 11.3 Dữ liệu BangGia (Các ngày trong tuần: Thứ 2 -> CN tức 2 -> 8, các buổi Sáng, Chiều, Tối)
-- Buổi Sáng: Ca 1 (06:00 - 07:30), Ca 2 (07:30 - 09:00)
-- Buổi Chiều: Ca 3 (15:00 - 16:30), Ca 4 (16:30 - 18:00)
-- Buổi Tối: Ca 5 (18:00 - 19:30), Ca 6 (19:30 - 21:00)
INSERT INTO `BangGia` (`MaLoai`, `Thu`, `Buoi`, `Ca`, `GioBatDau`, `GioKetThuc`, `Gia`) VALUES
-- LS01 Thứ 2 -> Thứ 6 (ngày thường)
('LS01', 2, 'Sáng', 1, '06:00:00', '07:30:00', 150000),
('LS01', 2, 'Sáng', 2, '07:30:00', '09:00:00', 180000),
('LS01', 2, 'Chiều', 3, '15:00:00', '16:30:00', 200000),
('LS01', 2, 'Chiều', 4, '16:30:00', '18:00:00', 250000),
('LS01', 2, 'Tối', 5, '18:00:00', '19:30:00', 300000),
('LS01', 2, 'Tối', 6, '19:30:00', '21:00:00', 300000),

-- Tương tự cho thứ 3 -> thứ 8 (copy mẫu các thứ chính)
('LS01', 3, 'Tối', 5, '18:00:00', '19:30:00', 300000),
('LS01', 4, 'Tối', 5, '18:00:00', '19:30:00', 300000),
('LS01', 5, 'Tối', 5, '18:00:00', '19:30:00', 300000),
('LS01', 6, 'Tối', 5, '18:00:00', '19:30:00', 320000),
('LS01', 7, 'Sáng', 1, '06:00:00', '07:30:00', 180000),
('LS01', 7, 'Chiều', 4, '16:30:00', '18:00:00', 280000),
('LS01', 7, 'Tối', 5, '18:00:00', '19:30:00', 350000),
('LS01', 8, 'Sáng', 1, '06:00:00', '07:30:00', 200000),
('LS01', 8, 'Chiều', 4, '16:30:00', '18:00:00', 300000),
('LS01', 8, 'Tối', 5, '18:00:00', '19:30:00', 350000),

-- LS02 Sân 7 người
('LS02', 2, 'Tối', 5, '18:00:00', '19:30:00', 500000),
('LS02', 2, 'Tối', 6, '19:30:00', '21:00:00', 500000),
('LS02', 7, 'Chiều', 4, '16:30:00', '18:00:00', 450000),
('LS02', 7, 'Tối', 5, '18:00:00', '19:30:00', 600000),
('LS02', 8, 'Chiều', 4, '16:30:00', '18:00:00', 500000),
('LS02', 8, 'Tối', 5, '18:00:00', '19:30:00', 600000);

-- 11.4 Dữ liệu SanCa (Các ca của các sân với trạng thái 'Trống' để test đặt sân)
-- Lưu ý: Lấy ngày hiện tại và các ngày tới trong năm 2026/2027 để người dùng test thoải mái
INSERT INTO `SanCa` (`MaSan`, `Ngay`, `STT`, `MaLoai`, `Thu`, `Buoi`, `Ca`, `TrangThai`) VALUES
('SAN01', '2026-11-30', 1, 'LS01', 2, 'Sáng', 1, 'Trống'),
('SAN01', '2026-11-30', 2, 'LS01', 2, 'Sáng', 2, 'Trống'),
('SAN01', '2026-11-30', 3, 'LS01', 2, 'Chiều', 4, 'Trống'),
('SAN01', '2026-11-30', 4, 'LS01', 2, 'Tối', 5, 'Trống'),
('SAN01', '2026-11-30', 5, 'LS01', 2, 'Tối', 6, 'Trống'),

('SAN02', '2026-11-30', 1, 'LS01', 2, 'Sáng', 1, 'Trống'),
('SAN02', '2026-11-30', 2, 'LS01', 2, 'Chiều', 3, 'Trống'),
('SAN02', '2026-11-30', 3, 'LS01', 2, 'Tối', 5, 'Trống'),

('SAN03', '2026-11-30', 1, 'LS02', 2, 'Tối', 5, 'Trống'),
('SAN03', '2026-11-30', 2, 'LS02', 2, 'Tối', 6, 'Trống'),

-- Ngày 2026-12-01 (Thứ 3)
('SAN01', '2026-12-01', 1, 'LS01', 3, 'Tối', 5, 'Trống'),
('SAN02', '2026-12-01', 1, 'LS01', 3, 'Tối', 5, 'Trống'),

-- Ngày cuối tuần 2026-12-05 (Thứ 7)
('SAN01', '2026-12-05', 1, 'LS01', 7, 'Sáng', 1, 'Trống'),
('SAN01', '2026-12-05', 2, 'LS01', 7, 'Chiều', 4, 'Trống'),
('SAN01', '2026-12-05', 3, 'LS01', 7, 'Tối', 5, 'Trống'),
('SAN03', '2026-12-05', 1, 'LS02', 7, 'Chiều', 4, 'Trống'),
('SAN03', '2026-12-05', 2, 'LS02', 7, 'Tối', 5, 'Trống'),

-- Thêm một ca mẫu để demo trường hợp 'Đã đặt'
('SAN02', '2026-12-05', 1, 'LS01', 7, 'Sáng', 1, 'Đã đặt');

-- 11.5 Dữ liệu TaiKhoan (Nhân viên & Khách hàng)
INSERT INTO `TaiKhoan` (`MaTK`, `TenDangNhap`, `MatKhau`, `HoTen`, `SoDienThoai`, `Email`, `Loai`) VALUES
('TK_NV01', 'nhanvien1', '123456', 'Nguyễn Văn Quản Lý', '0901234567', 'quanly@sanbong.vn', 'NV'),
('TK_NV02', 'nhanvien2', '123456', 'Trần Thị Thu Ngân', '0912345678', 'thungan@sanbong.vn', 'NV'),
('TK_KH01', 'khachhang1', '123456', 'Lê Hoàng Nam', '0987654321', 'nam.le@gmail.com', 'KH'),
('TK_KH02', 'khachhang2', '123456', 'Phạm Minh Tuấn', '0978123456', 'tuan.pm@gmail.com', 'KH'),
('TK_KH03', 'khachhang3', '123456', 'Đỗ Thành Đạt', '0933999888', 'dat.do@gmail.com', 'KH');

-- 11.6 Dữ liệu DichVu
INSERT INTO `DichVu` (`MaDV`, `TenDV`, `DonGia`, `DonViTinh`) VALUES
('DV01', 'Nước khoáng Lavie 500ml', 10000, 'Chai'),
('DV02', 'Nước tăng lực Revive Chanh muối', 15000, 'Chai'),
('DV03', 'Thuê bộ áo pitch (10 áo)', 50000, 'Bộ'),
('DV04', 'Thuê quả bóng thi đấu Molten FIFA', 30000, 'Quả');

-- 11.7 Dữ liệu Ca & CaTruc
INSERT INTO `Ca` (`Ngay`, `Ca`) VALUES
('2026-11-30', 1),
('2026-11-30', 2),
('2026-11-30', 3),
('2026-11-30', 4),
('2026-11-30', 5),
('2026-11-30', 6);

INSERT INTO `CaTruc` (`MaTK_NV`, `Ngay`, `Ca`, `GhiChu`) VALUES
('TK_NV01', '2026-11-30', 1, 'Trực mở cửa sân ca sáng'),
('TK_NV02', '2026-11-30', 5, 'Trực quản lý ca tối đông khách');

-- 11.8 Dữ liệu mẫu DangKy (Đã liên kết với SanCa 'SAN02' ngày 2026-12-05 STT 1)
INSERT INTO `DangKy` (`MaTK_KH`, `STT`, `NgayDangKy`, `TienCoc`, `GhiChu`, `MaSan`, `Ngay`, `STT_Ca`, `MaTK_NV_XacNhan`) VALUES
('TK_KH01', 1, '2026-11-28', 100000, 'Đặt sân đá giao hữu công ty cuối tuần', 'SAN02', '2026-12-05', 1, 'TK_NV01');

-- 11.9 Dữ liệu mẫu ChiTietDangKy
INSERT INTO `ChiTietDangKy` (`MaTK_KH`, `STT_DK`, `MaDV`, `SoLuong`, `DonGia`) VALUES
('TK_KH01', 1, 'DV01', 10, 10000),
('TK_KH01', 1, 'DV03', 1, 50000);

-- ====================================================================
-- HOÀN TẤT KHỞI TẠO CƠ SỞ DỮ LIỆU
-- ====================================================================
