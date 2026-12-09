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