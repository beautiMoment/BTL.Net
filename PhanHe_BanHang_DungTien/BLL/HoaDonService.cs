using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using QuanLyBanHang.DAL;
using QuanLyBanHang.DTO;

namespace QuanLyBanHang.BLL
{
    public class HoaDonService
    {
        private readonly AppDbContext _context;

        public HoaDonService(AppDbContext context) => _context = context;

        public List<SanPham> LaySanPhamConHang()
        {
            return _context.SanPhams
                .Where(sp => sp.SoLuongTon > 0 && sp.TrangThai == "Đang kinh doanh")
                .OrderBy(sp => sp.TenSP)
                .ToList();
        }

        // Nghiệp vụ cốt lõi: Tạo hóa đơn + Lưu chi tiết + Trừ tồn kho (Transaction)
        public int TaoHoaDon(int maKH, List<GioHangItem> gioHang)
        {
            if (gioHang == null || !gioHang.Any())
                throw new ArgumentException("Giỏ hàng đang trống.");

            using var transaction = _context.Database.BeginTransaction();
            try
            {
                var hoaDon = new HoaDon
                {
                    MaKH = maKH,
                    NgayLap = DateTime.Now,
                    TongTien = gioHang.Sum(x => x.ThanhTien),
                    TrangThai = "Đã thanh toán"
                };

                _context.HoaDons.Add(hoaDon);
                _context.SaveChanges();

                foreach (var item in gioHang)
                {
                    var sp = _context.SanPhams.FirstOrDefault(p => p.MaSP == item.MaSP)
                        ?? throw new InvalidOperationException($"Sản phẩm mã {item.MaSP} không tồn tại.");

                    if (sp.SoLuongTon < item.SoLuong)
                        throw new InvalidOperationException($"Sản phẩm '{sp.TenSP}' chỉ còn {sp.SoLuongTon} trong kho.");

                    sp.SoLuongTon -= item.SoLuong;

                    _context.ChiTietHoaDons.Add(new ChiTietHoaDon
                    {
                        MaHD = hoaDon.MaHD,
                        MaSP = item.MaSP,
                        SoLuong = item.SoLuong,
                        DonGia = item.DonGia,
                        ThanhTien = item.ThanhTien
                    });
                }

                _context.SaveChanges();
                transaction.Commit();
                return hoaDon.MaHD;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        // Nghiệp vụ hủy hóa đơn và hoàn trả tồn kho
        public void HuyHoaDon(int maHD)
        {
            using var transaction = _context.Database.BeginTransaction();
            try
            {
                var hoaDon = _context.HoaDons
                    .Include(h => h.ChiTietHoaDons)
                    .FirstOrDefault(h => h.MaHD == maHD)
                    ?? throw new InvalidOperationException("Không tìm thấy hóa đơn.");

                if (hoaDon.TrangThai == "Đã hủy")
                    throw new InvalidOperationException("Hóa đơn này đã được hủy trước đó.");

                hoaDon.TrangThai = "Đã hủy";

                foreach (var ct in hoaDon.ChiTietHoaDons)
                {
                    var sp = _context.SanPhams.Find(ct.MaSP);
                    if (sp != null) sp.SoLuongTon += ct.SoLuong;
                }

                _context.SaveChanges();
                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        // LINQ: Lọc đa tiêu chí + Sắp xếp + Liên kết bảng HoaDon & KhachHang
        public List<HoaDonViewDTO> TimKiemHoaDon(DateTime? tuNgay, DateTime? denNgay, string tuKhoaKH, string trangThai)
        {
            var query = _context.HoaDons.Include(h => h.KhachHang).AsQueryable();

            if (tuNgay.HasValue)
                query = query.Where(h => h.NgayLap >= tuNgay.Value.Date);
            if (denNgay.HasValue)
                query = query.Where(h => h.NgayLap < denNgay.Value.Date.AddDays(1));
            if (!string.IsNullOrWhiteSpace(tuKhoaKH))
            {
                string kw = tuKhoaKH.Trim().ToLower();
                query = query.Where(h =>
                    h.KhachHang!.HoTen.ToLower().Contains(kw) ||
                    h.KhachHang.SoDienThoai.Contains(kw));
            }
            if (!string.IsNullOrWhiteSpace(trangThai) && trangThai != "Tất cả")
                query = query.Where(h => h.TrangThai == trangThai);

            return query
                .OrderByDescending(h => h.NgayLap)
                .Select(h => new HoaDonViewDTO
                {
                    MaHD = h.MaHD,
                    NgayLap = h.NgayLap,
                    TenKhachHang = h.KhachHang!.HoTen,
                    SoDienThoai = h.KhachHang.SoDienThoai,
                    TongTien = h.TongTien,
                    TrangThai = h.TrangThai
                })
                .ToList();
        }

        // LINQ: Truy vấn chi tiết hóa đơn (ChiTietHoaDon + SanPham)
        public List<ChiTietHoaDonViewDTO> LayChiTietHoaDon(int maHD)
        {
            return _context.ChiTietHoaDons
                .Include(ct => ct.SanPham)
                .Where(ct => ct.MaHD == maHD)
                .Select(ct => new ChiTietHoaDonViewDTO
                {
                    MaSP = ct.MaSP,
                    TenSP = ct.SanPham!.TenSP,
                    SoLuong = ct.SoLuong,
                    DonGia = ct.DonGia,
                    ThanhTien = ct.ThanhTien
                })
                .ToList();
        }
    }
}
