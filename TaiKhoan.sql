-- =====================================================================
-- Bảng TaiKhoan: phục vụ đăng nhập và phân quyền (Admin / NhanVien)
-- Chạy trên database KhoHang. Bảng này độc lập, không nối khóa ngoại
-- với các bảng khác nên không ảnh hưởng phần việc của người khác.
-- =====================================================================
USE KhoHang;
GO

IF OBJECT_ID('dbo.TaiKhoan', 'U') IS NULL
BEGIN
    CREATE TABLE TaiKhoan (
        MaTK         INT            IDENTITY(1,1) PRIMARY KEY,
        TenDangNhap  NVARCHAR(50)   NOT NULL,
        MatKhauHash  NVARCHAR(255)  NOT NULL,   -- mật khẩu đã băm, KHÔNG phải mật khẩu thật
        HoTen        NVARCHAR(100)  NOT NULL,
        VaiTro       NVARCHAR(20)   NOT NULL,
        TrangThai    NVARCHAR(20)   NOT NULL DEFAULT N'Hoạt động',
        CONSTRAINT UQ_TaiKhoan_TenDangNhap UNIQUE (TenDangNhap),
        CONSTRAINT CK_TaiKhoan_VaiTro      CHECK (VaiTro IN (N'Admin', N'NhanVien')),
        CONSTRAINT CK_TaiKhoan_TrangThai   CHECK (TrangThai IN (N'Hoạt động', N'Khóa'))
    );
END
GO

-- Hai tài khoản mẫu (chạy lại không bị trùng)
--   admin     / Admin@123      -> vai trò Admin
--   nhanvien1 / NhanVien@123   -> vai trò NhanVien
IF NOT EXISTS (SELECT 1 FROM TaiKhoan WHERE TenDangNhap = N'admin')
    INSERT INTO TaiKhoan (TenDangNhap, MatKhauHash, HoTen, VaiTro)
    VALUES (N'admin',
            N'100000.2oKSEbkfqXMutQBn6EdJdQ==.aoKYx02BWvzUgsi6scUmej6bbsnFNuC3Z6olPD0Ghwg=',
            N'Quản trị viên', N'Admin');

IF NOT EXISTS (SELECT 1 FROM TaiKhoan WHERE TenDangNhap = N'nhanvien1')
    INSERT INTO TaiKhoan (TenDangNhap, MatKhauHash, HoTen, VaiTro)
    VALUES (N'nhanvien1',
            N'100000.w0gbJ8YyFV5K40zoSpU2Ew==.pSmiACFmCXCIz3IC6YbMy3tuioNbukPgqHpuAqrqn14=',
            N'Nhân viên bán hàng', N'NhanVien');
GO

SELECT MaTK, TenDangNhap, HoTen, VaiTro, TrangThai FROM TaiKhoan;
GO
