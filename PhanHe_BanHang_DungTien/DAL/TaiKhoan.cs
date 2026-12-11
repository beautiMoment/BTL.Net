using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyBanHang.DAL
{
    /// <summary>Một dòng của bảng TaiKhoan (người dùng phần mềm: Admin hoặc NhanVien).</summary>
    [Table("TaiKhoan")]
    public class TaiKhoan
    {
        [Key] public int MaTK { get; set; }
        public string TenDangNhap { get; set; } = string.Empty;
        public string MatKhauHash { get; set; } = string.Empty;
        public string HoTen { get; set; } = string.Empty;
        public string VaiTro { get; set; } = "NhanVien";
        public string TrangThai { get; set; } = "Hoạt động";
    }
}