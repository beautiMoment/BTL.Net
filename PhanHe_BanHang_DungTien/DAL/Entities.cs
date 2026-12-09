using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyBanHang.DAL
{
    [Table("DanhMuc")]
    public class DanhMuc
    {
        [Key] public int MaDM { get; set; }
        public string TenDM { get; set; } = string.Empty;
        public string? MoTa { get; set; }
        public ICollection<SanPham> SanPhams { get; set; } = new List<SanPham>();
    }

    [Table("SanPham")]
    public class SanPham
    {
        [Key] public int MaSP { get; set; }
        public string TenSP { get; set; } = string.Empty;
        public int MaDM { get; set; }
        public string DonViTinh { get; set; } = string.Empty;
        public decimal GiaNhap { get; set; }
        public decimal GiaBan { get; set; }
        public int SoLuongTon { get; set; }
        public string TrangThai { get; set; } = "Đang kinh doanh";

        [ForeignKey("MaDM")]
        public DanhMuc? DanhMuc { get; set; }
    }

    [Table("KhachHang")]
    public class KhachHang
    {
        [Key] public int MaKH { get; set; }
        public string HoTen { get; set; } = string.Empty;
        public string SoDienThoai { get; set; } = string.Empty;
        public string? DiaChi { get; set; }
        public ICollection<HoaDon> HoaDons { get; set; } = new List<HoaDon>();
    }

    [Table("HoaDon")]
    public class HoaDon
    {
        [Key] public int MaHD { get; set; }
        public DateTime NgayLap { get; set; }
        public int MaKH { get; set; }
        public decimal TongTien { get; set; }
        public string TrangThai { get; set; } = "Đã thanh toán";

        [ForeignKey("MaKH")]
        public KhachHang? KhachHang { get; set; }
        public ICollection<ChiTietHoaDon> ChiTietHoaDons { get; set; } = new List<ChiTietHoaDon>();
    }

    [Table("ChiTietHoaDon")]
    public class ChiTietHoaDon
    {
        public int MaHD { get; set; }
        public int MaSP { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
        public decimal ThanhTien { get; set; }

        [ForeignKey("MaHD")]
        public HoaDon? HoaDon { get; set; }

        [ForeignKey("MaSP")]
        public SanPham? SanPham { get; set; }
    }
}
