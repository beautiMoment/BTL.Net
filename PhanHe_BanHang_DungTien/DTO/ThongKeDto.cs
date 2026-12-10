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