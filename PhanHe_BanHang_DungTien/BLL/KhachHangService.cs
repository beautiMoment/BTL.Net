using System;
using System.Collections.Generic;
using System.Linq;
using QuanLyBanHang.DAL;

namespace QuanLyBanHang.BLL
{
    public class KhachHangService
    {
        private readonly AppDbContext _context;

        public KhachHangService(AppDbContext context) => _context = context;

        // Tìm kiếm đa tiêu chí (LINQ Where + OrderBy)
        public List<KhachHang> TimKiem(string tuKhoa = "")
        {
            var query = _context.KhachHangs.AsQueryable();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                string kw = tuKhoa.Trim().ToLower();
                query = query.Where(k =>
                    k.HoTen.ToLower().Contains(kw) ||
                    k.SoDienThoai.Contains(kw));
            }

            return query.OrderBy(k => k.HoTen).ToList();
        }

        public void Them(KhachHang kh)
        {
            Validate(kh);
            if (_context.KhachHangs.Any(k => k.SoDienThoai == kh.SoDienThoai.Trim()))
                throw new InvalidOperationException("Số điện thoại này đã tồn tại.");

            kh.HoTen = kh.HoTen.Trim();
            kh.SoDienThoai = kh.SoDienThoai.Trim();
            kh.DiaChi = kh.DiaChi?.Trim();

            _context.KhachHangs.Add(kh);
            _context.SaveChanges();
        }

        public void Sua(KhachHang kh)
        {
            Validate(kh);
            var existing = _context.KhachHangs.Find(kh.MaKH)
                ?? throw new InvalidOperationException("Không tìm thấy khách hàng.");

            if (_context.KhachHangs.Any(k => k.SoDienThoai == kh.SoDienThoai.Trim() && k.MaKH != kh.MaKH))
                throw new InvalidOperationException("Số điện thoại đã thuộc về khách hàng khác.");

            existing.HoTen = kh.HoTen.Trim();
            existing.SoDienThoai = kh.SoDienThoai.Trim();
            existing.DiaChi = kh.DiaChi?.Trim();
            _context.SaveChanges();
        }

        public void Xoa(int maKH)
        {
            var kh = _context.KhachHangs.Find(maKH)
                ?? throw new InvalidOperationException("Không tìm thấy khách hàng.");

            if (_context.HoaDons.Any(h => h.MaKH == maKH))
                throw new InvalidOperationException("Không thể xóa khách hàng đã có lịch sử mua hàng.");

            _context.KhachHangs.Remove(kh);
            _context.SaveChanges();
        }

        private void Validate(KhachHang kh)
        {
            if (string.IsNullOrWhiteSpace(kh.HoTen))
                throw new ArgumentException("Họ tên không được để trống.");
            if (string.IsNullOrWhiteSpace(kh.SoDienThoai) || kh.SoDienThoai.Trim().Length < 9 || !kh.SoDienThoai.Trim().All(char.IsDigit))
                throw new ArgumentException("Số điện thoại phải gồm 9–11 chữ số.");
        }
    }
}