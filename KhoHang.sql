-- =============================================
-- TẠO CƠ SỞ DỮ LIỆU KhoHang
-- =============================================
IF DB_ID('KhoHang') IS NOT NULL
    DROP DATABASE KhoHang;
GO

CREATE DATABASE KhoHang;
GO

USE KhoHang;
GO

-- =============================================
-- 1. BẢNG DanhMuc (bảng gốc, không có FK)
-- =============================================
CREATE TABLE DanhMuc (
    MaDM    INT           IDENTITY(1,1) PRIMARY KEY,
    TenDM   NVARCHAR(100) NOT NULL,
    MoTa    NVARCHAR(255) NULL
);
GO

-- =============================================
-- 2. BẢNG SanPham (FK -> DanhMuc)
-- =============================================
CREATE TABLE SanPham (
    MaSP        INT            IDENTITY(1,1) PRIMARY KEY,
    TenSP       NVARCHAR(150)  NOT NULL,
    MaDM        INT            NOT NULL,
    DonViTinh   NVARCHAR(50)   NULL,
    GiaBan      DECIMAL(18,2)  NOT NULL DEFAULT 0,
    SoLuongTon  INT            NOT NULL DEFAULT 0,
    TrangThai   NVARCHAR(50)   NULL,
    CONSTRAINT FK_SanPham_DanhMuc 
        FOREIGN KEY (MaDM) REFERENCES DanhMuc(MaDM),

        -- ✅ Điều kiện CHECK theo yêu cầu
    CONSTRAINT CK_SanPham_GiaBan     CHECK (GiaBan > 0),
    CONSTRAINT CK_SanPham_SoLuongTon CHECK (SoLuongTon >= 0)
);
GO

-- =============================================
-- 3. BẢNG KhachHang (bảng gốc, không có FK)
-- =============================================
CREATE TABLE KhachHang (
    MaKH        INT           IDENTITY(1,1) PRIMARY KEY,
    HoTen       NVARCHAR(100) NOT NULL,
    SoDienThoai NVARCHAR(20)  NULL,
    DiaChi      NVARCHAR(255) NULL
);
GO

-- =============================================
-- 4. BẢNG HoaDon (FK -> KhachHang)
-- =============================================
CREATE TABLE HoaDon (
    MaHD      INT            IDENTITY(1,1) PRIMARY KEY,
    NgayLap   DATE           NOT NULL DEFAULT GETDATE(),
    MaKH      INT            NOT NULL,
    TongTien  DECIMAL(18,2)  NOT NULL DEFAULT 0,
    TrangThai NVARCHAR(50)   NULL,
    CONSTRAINT FK_HoaDon_KhachHang 
        FOREIGN KEY (MaKH) REFERENCES KhachHang(MaKH)
);
GO

-- =============================================
-- 5. BẢNG ChiTietHoaDon (FK -> HoaDon, SanPham)
-- =============================================
CREATE TABLE ChiTietHoaDon (
    ID        INT            IDENTITY(1,1) PRIMARY KEY,
    MaHD      INT            NOT NULL,
    MaSP      INT            NOT NULL,
    SoLuong   INT            NOT NULL DEFAULT 1,
    DonGia    DECIMAL(18,2)  NOT NULL DEFAULT 0,
    ThanhTien DECIMAL(18,2)  NOT NULL DEFAULT 0,
    CONSTRAINT FK_CTHD_HoaDon 
        FOREIGN KEY (MaHD) REFERENCES HoaDon(MaHD),
    CONSTRAINT FK_CTHD_SanPham 
        FOREIGN KEY (MaSP) REFERENCES SanPham(MaSP)
);
GO

-- =============================================
-- KIỂM TRA
-- =============================================
SELECT TABLE_NAME 
FROM INFORMATION_SCHEMA.TABLES 
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME;
GO

--Them du lieu mau va them gia nhap vao SanPham
--
--
--
--
--
-- =====================================================================
-- Script bổ sung cho database KhoHang
--   1) Thêm cột GiaNhap vào bảng SanPham (nếu chưa có)
--   2) Thêm danh mục, sản phẩm mẫu
--   3) Thêm vài hóa đơn mẫu để thử chức năng thống kê
-- Chạy bằng: chuột phải database KhoHang -> New Query -> dán -> Execute
-- LƯU Ý: phần 2 và 3 chỉ nên chạy MỘT LẦN (chạy lại sẽ bị trùng sản phẩm/hóa đơn)
-- =====================================================================
USE KhoHang;
GO
 
-- ---------------------------------------------------------------------
-- 1) Thêm cột GiaNhap (an toàn: có rồi thì bỏ qua)
-- ---------------------------------------------------------------------
IF COL_LENGTH('SanPham', 'GiaNhap') IS NULL
    ALTER TABLE SanPham ADD GiaNhap DECIMAL(18,2) NOT NULL DEFAULT 0;
GO
 
-- ---------------------------------------------------------------------
-- 2) Danh mục + sản phẩm mẫu
-- ---------------------------------------------------------------------
INSERT INTO DanhMuc (TenDM, MoTa)
SELECT v.TenDM, v.MoTa
FROM (VALUES
    (N'Văn phòng phẩm', N'Bút, vở, giấy in'),
    (N'Đồ uống',        N'Nước suối, cà phê, trà'),
    (N'Thực phẩm khô',  N'Mì, gạo, đồ khô'),
    (N'Đồ gia dụng',    N'Thiết bị dùng trong gia đình'),
    (N'Điện tử',        N'Phụ kiện điện tử')
) AS v(TenDM, MoTa)
WHERE NOT EXISTS (SELECT 1 FROM DanhMuc d WHERE d.TenDM = v.TenDM);
 
INSERT INTO SanPham (TenSP, MaDM, DonViTinh, GiaNhap, GiaBan, SoLuongTon, TrangThai)
SELECT v.TenSP, d.MaDM, v.DonViTinh, v.GiaNhap, v.GiaBan, v.SoLuongTon, N'Đang kinh doanh'
FROM (VALUES
    (N'Bút bi Thiên Long',        N'Văn phòng phẩm', N'cái',   3000,    5000,   200),
    (N'Vở kẻ ngang 96 trang',     N'Văn phòng phẩm', N'quyển', 6000,    9000,   150),
    (N'Giấy A4 Double A',         N'Văn phòng phẩm', N'ram',   60000,   78000,  4),
    (N'Nước suối Aquafina 500ml', N'Đồ uống',        N'chai',  4000,    6000,   300),
    (N'Cà phê G7 hộp 18 gói',     N'Đồ uống',        N'hộp',   38000,   52000,  3),
    (N'Mì Hảo Hảo thùng 30 gói',  N'Thực phẩm khô',  N'thùng', 98000,   115000, 40),
    (N'Gạo ST25 túi 5kg',         N'Thực phẩm khô',  N'túi',   110000,  135000, 25),
    (N'Nồi cơm điện 1.8L',        N'Đồ gia dụng',    N'cái',   450000,  590000, 8),
    (N'Bình đun siêu tốc',        N'Đồ gia dụng',    N'cái',   180000,  249000, 5),
    (N'Tai nghe Bluetooth',       N'Điện tử',        N'cái',   220000,  320000, 12),
    (N'Sạc dự phòng 10000mAh',    N'Điện tử',        N'cái',   250000,  350000, 2)
) AS v(TenSP, TenDM, DonViTinh, GiaNhap, GiaBan, SoLuongTon)
JOIN DanhMuc d ON d.TenDM = v.TenDM;
GO
 
-- ---------------------------------------------------------------------
-- 3) Hóa đơn mẫu (để có số liệu thử thống kê)
--    Lưu ý: chỉ để thử thống kê, không trừ tồn kho.
--    Có 1 hóa đơn "Đã hủy" để kiểm tra nó KHÔNG bị tính vào doanh thu.
-- ---------------------------------------------------------------------
IF NOT EXISTS (SELECT 1 FROM KhachHang)
    INSERT INTO KhachHang (HoTen, SoDienThoai, DiaChi)
    VALUES (N'Khách lẻ', N'0000000000', N'Tại quầy');
 
DECLARE @kh INT = (SELECT TOP 1 MaKH FROM KhachHang ORDER BY MaKH);
DECLARE @hd INT;
 
-- Hóa đơn 1 (01/12)
INSERT INTO HoaDon (NgayLap, MaKH, TongTien, TrangThai) VALUES ('2026-12-01', @kh, 0, N'Đã thanh toán');
SET @hd = SCOPE_IDENTITY();
INSERT INTO ChiTietHoaDon (MaHD, MaSP, SoLuong, DonGia, ThanhTien)
SELECT @hd, sp.MaSP, v.SoLuong, sp.GiaBan, v.SoLuong * sp.GiaBan
FROM (VALUES (N'Bút bi Thiên Long', 10), (N'Vở kẻ ngang 96 trang', 5)) AS v(TenSP, SoLuong)
JOIN SanPham sp ON sp.TenSP = v.TenSP;
 
-- Hóa đơn 2 (03/12)
INSERT INTO HoaDon (NgayLap, MaKH, TongTien, TrangThai) VALUES ('2026-12-03', @kh, 0, N'Đã thanh toán');
SET @hd = SCOPE_IDENTITY();
INSERT INTO ChiTietHoaDon (MaHD, MaSP, SoLuong, DonGia, ThanhTien)
SELECT @hd, sp.MaSP, v.SoLuong, sp.GiaBan, v.SoLuong * sp.GiaBan
FROM (VALUES (N'Nồi cơm điện 1.8L', 1), (N'Gạo ST25 túi 5kg', 2)) AS v(TenSP, SoLuong)
JOIN SanPham sp ON sp.TenSP = v.TenSP;
 
-- Hóa đơn 3 (05/12)
INSERT INTO HoaDon (NgayLap, MaKH, TongTien, TrangThai) VALUES ('2026-12-05', @kh, 0, N'Đã thanh toán');
SET @hd = SCOPE_IDENTITY();
INSERT INTO ChiTietHoaDon (MaHD, MaSP, SoLuong, DonGia, ThanhTien)
SELECT @hd, sp.MaSP, v.SoLuong, sp.GiaBan, v.SoLuong * sp.GiaBan
FROM (VALUES (N'Tai nghe Bluetooth', 2), (N'Nước suối Aquafina 500ml', 20), (N'Bút bi Thiên Long', 5)) AS v(TenSP, SoLuong)
JOIN SanPham sp ON sp.TenSP = v.TenSP;
 
-- Hóa đơn 4 (08/12) - ĐÃ HỦY, không được tính vào doanh thu
INSERT INTO HoaDon (NgayLap, MaKH, TongTien, TrangThai) VALUES ('2026-12-08', @kh, 0, N'Đã hủy');
SET @hd = SCOPE_IDENTITY();
INSERT INTO ChiTietHoaDon (MaHD, MaSP, SoLuong, DonGia, ThanhTien)
SELECT @hd, sp.MaSP, v.SoLuong, sp.GiaBan, v.SoLuong * sp.GiaBan
FROM (VALUES (N'Sạc dự phòng 10000mAh', 3)) AS v(TenSP, SoLuong)
JOIN SanPham sp ON sp.TenSP = v.TenSP;
 
-- Hóa đơn 5 (09/12)
INSERT INTO HoaDon (NgayLap, MaKH, TongTien, TrangThai) VALUES ('2026-12-09', @kh, 0, N'Đã thanh toán');
SET @hd = SCOPE_IDENTITY();
INSERT INTO ChiTietHoaDon (MaHD, MaSP, SoLuong, DonGia, ThanhTien)
SELECT @hd, sp.MaSP, v.SoLuong, sp.GiaBan, v.SoLuong * sp.GiaBan
FROM (VALUES (N'Mì Hảo Hảo thùng 30 gói', 3), (N'Cà phê G7 hộp 18 gói', 1), (N'Bút bi Thiên Long', 20)) AS v(TenSP, SoLuong)
JOIN SanPham sp ON sp.TenSP = v.TenSP;
 
-- Tính lại TongTien của từng hóa đơn từ các dòng chi tiết
UPDATE h
SET TongTien = ISNULL((SELECT SUM(ct.ThanhTien) FROM ChiTietHoaDon ct WHERE ct.MaHD = h.MaHD), 0)
FROM HoaDon h;
GO
 
-- Kiểm tra nhanh
SELECT TrangThai, COUNT(*) AS SoHoaDon, SUM(TongTien) AS TongTien FROM HoaDon GROUP BY TrangThai;
SELECT MaSP, TenSP, GiaNhap, GiaBan, SoLuongTon FROM SanPham ORDER BY MaSP;
GO