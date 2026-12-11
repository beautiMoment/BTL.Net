using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using QuanLyBanHang.DAL;   // nếu gạch đỏ: mở AppDbContext.cs, xem dòng "namespace ..." rồi sửa cho giống
using QuanLyBanHang.DTO;

namespace QuanLyBanHang.BLL
{
    /// <summary>
    /// Xử lý nghiệp vụ thống kê doanh thu và tồn kho.
    /// Mọi truy vấn dùng LINQ; chỉ tính hóa đơn có trạng thái "Đã thanh toán".
    /// </summary>
    public class ThongKeService
    {

        private const string TT_DA_THANH_TOAN = "Đã thanh toán";
        private const int NGUONG_SAP_HET = 5;


        /// <summary>
        /// LINQ #1 - Where + GroupBy + Sum + Count + OrderBy.
        /// Doanh thu theo từng ngày trong khoảng [tuNgay, denNgay].
        /// </summary>
        public List<DoanhThuNgayDto> DoanhThuTheoNgay(DateTime tuNgay, DateTime denNgay)
        {
            DateTime batDau = tuNgay.Date;
            DateTime ketThuc = denNgay.Date.AddDays(1); // lấy hết ngày cuối

            using var db = new AppDbContext();
            return db.HoaDons
                .Where(h => h.TrangThai == TT_DA_THANH_TOAN
                         && h.NgayLap >= batDau && h.NgayLap < ketThuc)
                .GroupBy(h => h.NgayLap.Date)
                .Select(g => new DoanhThuNgayDto
                {
                    Ngay = g.Key,
                    SoHoaDon = g.Count(),
                    DoanhThu = g.Sum(h => h.TongTien)
                })
                .OrderBy(x => x.Ngay)
                .ToList();
        }

        /// <summary>
        /// Doanh thu theo ngày, tháng hoặc năm (dùng cho bảng và biểu đồ).
        /// Lấy doanh thu từng ngày từ database trước, rồi gom tiếp theo tháng/năm
        /// bằng LINQ GroupBy trong bộ nhớ (dữ liệu đã được gom nên rất nhẹ).
        /// </summary>
        public List<DoanhThuKyDto> DoanhThuTheoKy(DateTime tuNgay, DateTime denNgay, KieuThongKe kieu)
        {
            var theoNgay = DoanhThuTheoNgay(tuNgay, denNgay);

            switch (kieu)
            {
                case KieuThongKe.Thang:
                    return theoNgay
                        .GroupBy(x => new { x.Ngay.Year, x.Ngay.Month })
                        .Select(g => new DoanhThuKyDto
                        {
                            Nhan = $"{g.Key.Month:00}/{g.Key.Year}",
                            MocThoiGian = new DateTime(g.Key.Year, g.Key.Month, 1),
                            SoHoaDon = g.Sum(x => x.SoHoaDon),
                            DoanhThu = g.Sum(x => x.DoanhThu)
                        })
                        .OrderBy(x => x.MocThoiGian)
                        .ToList();

                case KieuThongKe.Nam:
                    return theoNgay
                        .GroupBy(x => x.Ngay.Year)
                        .Select(g => new DoanhThuKyDto
                        {
                            Nhan = g.Key.ToString(),
                            MocThoiGian = new DateTime(g.Key, 1, 1),
                            SoHoaDon = g.Sum(x => x.SoHoaDon),
                            DoanhThu = g.Sum(x => x.DoanhThu)
                        })
                        .OrderBy(x => x.MocThoiGian)
                        .ToList();

                default: // theo ngày
                    return theoNgay
                        .Select(x => new DoanhThuKyDto
                        {
                            Nhan = x.Ngay.ToString("dd/MM/yyyy"),
                            MocThoiGian = x.Ngay,
                            SoHoaDon = x.SoHoaDon,
                            DoanhThu = x.DoanhThu
                        })
                        .OrderBy(x => x.MocThoiGian)
                        .ToList();
            }
        }

        /// <summary>
        /// LINQ #2 - Join 3 bảng + GroupBy + OrderByDescending + Take.
        /// Top sản phẩm bán chạy nhất theo số lượng bán.
        /// </summary>
        public List<TopSanPhamDto> TopSanPhamBanChay(DateTime tuNgay, DateTime denNgay, int top = 5)
        {
            DateTime batDau = tuNgay.Date;
            DateTime ketThuc = denNgay.Date.AddDays(1);

            using var db = new AppDbContext();
            var query =
                from ct in db.ChiTietHoaDons
                join hd in db.HoaDons on ct.MaHD equals hd.MaHD
                join sp in db.SanPhams on ct.MaSP equals sp.MaSP
                where hd.TrangThai == TT_DA_THANH_TOAN
                   && hd.NgayLap >= batDau && hd.NgayLap < ketThuc
                group ct by new { sp.MaSP, sp.TenSP } into g
                select new TopSanPhamDto
                {
                    MaSP = g.Key.MaSP,
                    TenSP = g.Key.TenSP,
                    SoLuongBan = g.Sum(x => x.SoLuong),
                    DoanhThu = g.Sum(x => x.ThanhTien)
                };

            return query
                .OrderByDescending(x => x.SoLuongBan)
                .Take(top)
                .ToList();
        }

        /// <summary>
        /// LINQ #3 - Join 4 bảng + GroupBy + Sum.
        /// Doanh thu theo từng danh mục sản phẩm.
        /// </summary>
        public List<DoanhThuDanhMucDto> DoanhThuTheoDanhMuc(DateTime tuNgay, DateTime denNgay)
        {
            DateTime batDau = tuNgay.Date;
            DateTime ketThuc = denNgay.Date.AddDays(1);

            using var db = new AppDbContext();
            var query =
                from ct in db.ChiTietHoaDons
                join hd in db.HoaDons on ct.MaHD equals hd.MaHD
                join sp in db.SanPhams on ct.MaSP equals sp.MaSP
                join dm in db.DanhMucs on sp.MaDM equals dm.MaDM
                where hd.TrangThai == TT_DA_THANH_TOAN
                   && hd.NgayLap >= batDau && hd.NgayLap < ketThuc
                group ct by dm.TenDM into g
                select new DoanhThuDanhMucDto
                {
                    TenDM = g.Key,
                    DoanhThu = g.Sum(x => x.ThanhTien)
                };

            return query.OrderByDescending(x => x.DoanhThu).ToList();
        }

        /// <summary>
        /// LINQ #4 - Join 2 bảng + Where + OrderBy + Select.
        /// Danh sách sản phẩm sắp hết hàng (tồn kho &lt;= ngưỡng), ít nhất lên đầu.
        /// </summary>
        public List<TonKhoThapDto> SanPhamTonKhoThap(int nguong = NGUONG_SAP_HET)
        {
            using var db = new AppDbContext();
            var query =
                from sp in db.SanPhams
                join dm in db.DanhMucs on sp.MaDM equals dm.MaDM
                where sp.SoLuongTon <= nguong
                orderby sp.SoLuongTon
                select new TonKhoThapDto
                {
                    MaSP = sp.MaSP,
                    TenSP = sp.TenSP,
                    TenDM = dm.TenDM,
                    SoLuongTon = sp.SoLuongTon
                };

            return query.ToList();
        }

        /// <summary>
        /// LINQ #5 - Sum + Count: 4 chỉ số tổng quan (KPI cards).
        /// </summary>
        public TongQuanDto LayTongQuan()
        {
            using var db = new AppDbContext();
            var hoaDonOk = db.HoaDons.Where(h => h.TrangThai == TT_DA_THANH_TOAN);

            return new TongQuanDto
            {
                // (decimal?) để không lỗi khi chưa có hóa đơn nào
                TongDoanhThu = hoaDonOk.Sum(h => (decimal?)h.TongTien) ?? 0,
                SoHoaDonThanhCong = hoaDonOk.Count(),
                SoSanPham = db.SanPhams.Count(),
                SoSapHetHang = db.SanPhams.Count(s => s.SoLuongTon <= NGUONG_SAP_HET)
            };
        }
    }
}