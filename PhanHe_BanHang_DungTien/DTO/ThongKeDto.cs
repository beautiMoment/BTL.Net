using System;

namespace QuanLyBanHang.DTO
{
    /// <summary>Doanh thu của một ngày (dùng cho bảng và biểu đồ doanh thu).</summary>
    public class DoanhThuNgayDto
    {
        public DateTime Ngay { get; set; }
        public int SoHoaDon { get; set; }
        public decimal DoanhThu { get; set; }
    }

    /// <summary>Cách gom doanh thu: theo ngày, theo tháng hoặc theo năm.</summary>
    public enum KieuThongKe
    {
        Ngay = 0,
        Thang = 1,
        Nam = 2
    }

    /// <summary>Doanh thu của một kỳ (một ngày, một tháng hoặc một năm).</summary>
    public class DoanhThuKyDto
    {
        public string Nhan { get; set; } = "";        // chữ hiển thị: 03/12/2026, 12/2026 hoặc 2026
        public DateTime MocThoiGian { get; set; }     // dùng để sắp xếp đúng thứ tự thời gian
        public int SoHoaDon { get; set; }
        public decimal DoanhThu { get; set; }
    }

    /// <summary>Một dòng trong bảng "Top sản phẩm bán chạy".</summary>
    public class TopSanPhamDto
    {
        public int MaSP { get; set; }
        public string TenSP { get; set; } = "";
        public int SoLuongBan { get; set; }
        public decimal DoanhThu { get; set; }
    }

    /// <summary>Doanh thu theo từng danh mục sản phẩm.</summary>
    public class DoanhThuDanhMucDto
    {
        public string TenDM { get; set; } = "";
        public decimal DoanhThu { get; set; }
    }

    /// <summary>Một dòng trong bảng "Sản phẩm tồn kho thấp".</summary>
    public class TonKhoThapDto
    {
        public int MaSP { get; set; }
        public string TenSP { get; set; } = "";
        public string TenDM { get; set; } = "";
        public int SoLuongTon { get; set; }
    }

    /// <summary>4 chỉ số tổng quan (KPI) hiển thị trên đầu trang thống kê.</summary>
    public class TongQuanDto
    {
        public decimal TongDoanhThu { get; set; }
        public int SoHoaDonThanhCong { get; set; }
        public int SoSanPham { get; set; }
        public int SoSapHetHang { get; set; }
    }
}