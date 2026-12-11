using System;
using System.Collections.Generic;
using System.Linq;
using ClosedXML.Excel;
using QuanLyBanHang.DTO;

namespace QuanLyBanHang.BLL
{
    /// <summary>
    /// Xuất báo cáo thống kê ra file Excel (.xlsx) gồm 5 sheet:
    /// Tổng quan | Doanh thu | Top sản phẩm | Theo danh mục | Tồn kho thấp.
    /// Dữ liệu lấy lại từ ThongKeService (cùng các truy vấn LINQ đã dùng cho form).
    /// Cần cài NuGet: ClosedXML.
    /// </summary>
    public class BaoCaoExcelService
    {
        private readonly ThongKeService _thongKe = new();

        private static readonly XLColor MauTieuDe = XLColor.FromHtml("#0066CC");
        private const string DINH_DANG_SO = "#,##0";

        public void XuatBaoCao(string duongDan, DateTime tuNgay, DateTime denNgay,
                               KieuThongKe kieu, int soLuongTop)
        {
            if (string.IsNullOrWhiteSpace(duongDan))
                throw new ArgumentException("Chưa chọn nơi lưu file.");
            if (tuNgay.Date > denNgay.Date)
                throw new ArgumentException("'Từ ngày' không được lớn hơn 'Đến ngày'.");

            // 1) Lấy dữ liệu từ các hàm LINQ của ThongKeService
            var doanhThu = _thongKe.DoanhThuTheoKy(tuNgay, denNgay, kieu);
            var topSanPham = _thongKe.TopSanPhamBanChay(tuNgay, denNgay, soLuongTop);
            var danhMuc = _thongKe.DoanhThuTheoDanhMuc(tuNgay, denNgay);
            var tonKho = _thongKe.SanPhamTonKhoThap();
            var tongQuan = _thongKe.LayTongQuan();

            // 2) Dựng workbook, mỗi loại báo cáo một sheet
            using var wb = new XLWorkbook();
            TaoSheetTongQuan(wb, tuNgay, denNgay, doanhThu, tongQuan);
            TaoSheetDoanhThu(wb, tuNgay, denNgay, kieu, doanhThu);
            TaoSheetTopSanPham(wb, tuNgay, denNgay, topSanPham);
            TaoSheetDanhMuc(wb, tuNgay, denNgay, danhMuc);
            TaoSheetTonKho(wb, tonKho);

            // 3) Lưu file
            wb.SaveAs(duongDan);
        }

        // =====================================================================
        // CÁC SHEET
        // =====================================================================
        private static void TaoSheetTongQuan(XLWorkbook wb, DateTime tu, DateTime den,
                                             List<DoanhThuKyDto> doanhThu, TongQuanDto tq)
        {
            var ws = wb.Worksheets.Add("Tổng quan");
            int d = GhiTieuDe(ws, "BÁO CÁO TỔNG QUAN BÁN HÀNG & KHO", KyBaoCao(tu, den));
            GhiTieuDeBang(ws, d, "Chỉ tiêu", "Giá trị");

            var dong = new List<(string Ten, decimal GiaTri)>
            {
                ("Doanh thu trong kỳ (đ)",            doanhThu.Sum(x => x.DoanhThu)),
                ("Số hóa đơn đã thanh toán trong kỳ", doanhThu.Sum(x => x.SoHoaDon)),
                ("Tổng doanh thu toàn hệ thống (đ)",  tq.TongDoanhThu),
                ("Tổng số hóa đơn đã thanh toán",     tq.SoHoaDonThanhCong),
                ("Số sản phẩm",                       tq.SoSanPham),
                ("Số mặt hàng sắp hết (≤ 5)",         tq.SoSapHetHang)
            };

            int r = d + 1;
            foreach (var (ten, giaTri) in dong)
            {
                ws.Cell(r, 1).Value = ten;
                ws.Cell(r, 2).Value = giaTri;
                r++;
            }

            ws.Range(d + 1, 2, r - 1, 2).Style.NumberFormat.Format = DINH_DANG_SO;
            HoanThienBang(ws, d, r - 1, 2);
        }

        private static void TaoSheetDoanhThu(XLWorkbook wb, DateTime tu, DateTime den,
                                             KieuThongKe kieu, List<DoanhThuKyDto> ds)
        {
            string tenKy = kieu == KieuThongKe.Thang ? "Tháng"
                         : kieu == KieuThongKe.Nam ? "Năm" : "Ngày";

            var ws = wb.Worksheets.Add("Doanh thu");
            int d = GhiTieuDe(ws, $"BÁO CÁO DOANH THU THEO {tenKy.ToUpper()}", KyBaoCao(tu, den));
            GhiTieuDeBang(ws, d, tenKy, "Số hóa đơn", "Doanh thu (đ)");

            if (ds.Count == 0) { GhiKhongCoDuLieu(ws, d + 1); return; }

            int r = d + 1;
            foreach (var x in ds)
            {
                ws.Cell(r, 1).Value = x.Nhan;
                ws.Cell(r, 2).Value = x.SoHoaDon;
                ws.Cell(r, 3).Value = x.DoanhThu;
                r++;
            }

            // Dòng tổng cộng
            ws.Cell(r, 1).Value = "Tổng cộng";
            ws.Cell(r, 2).Value = ds.Sum(x => x.SoHoaDon);
            ws.Cell(r, 3).Value = ds.Sum(x => x.DoanhThu);
            ws.Range(r, 1, r, 3).Style.Font.Bold = true;

            ws.Range(d + 1, 2, r, 3).Style.NumberFormat.Format = DINH_DANG_SO;
            HoanThienBang(ws, d, r, 3);
        }

        private static void TaoSheetTopSanPham(XLWorkbook wb, DateTime tu, DateTime den,
                                               List<TopSanPhamDto> ds)
        {
            var ws = wb.Worksheets.Add("Top sản phẩm");
            int d = GhiTieuDe(ws, "TOP SẢN PHẨM BÁN CHẠY", KyBaoCao(tu, den));
            GhiTieuDeBang(ws, d, "Hạng", "Mã SP", "Tên sản phẩm", "Số lượng bán", "Doanh thu (đ)");

            if (ds.Count == 0) { GhiKhongCoDuLieu(ws, d + 1); return; }

            int r = d + 1;
            int hang = 1;
            foreach (var x in ds)
            {
                ws.Cell(r, 1).Value = hang++;
                ws.Cell(r, 2).Value = x.MaSP;
                ws.Cell(r, 3).Value = x.TenSP;
                ws.Cell(r, 4).Value = x.SoLuongBan;
                ws.Cell(r, 5).Value = x.DoanhThu;
                r++;
            }

            ws.Range(d + 1, 4, r - 1, 5).Style.NumberFormat.Format = DINH_DANG_SO;
            HoanThienBang(ws, d, r - 1, 5);
        }

        private static void TaoSheetDanhMuc(XLWorkbook wb, DateTime tu, DateTime den,
                                            List<DoanhThuDanhMucDto> ds)
        {
            var ws = wb.Worksheets.Add("Theo danh mục");
            int d = GhiTieuDe(ws, "DOANH THU THEO DANH MỤC", KyBaoCao(tu, den));
            GhiTieuDeBang(ws, d, "Danh mục", "Doanh thu (đ)", "Tỷ trọng");

            if (ds.Count == 0) { GhiKhongCoDuLieu(ws, d + 1); return; }

            decimal tong = ds.Sum(x => x.DoanhThu);
            int r = d + 1;
            foreach (var x in ds)
            {
                ws.Cell(r, 1).Value = x.TenDM;
                ws.Cell(r, 2).Value = x.DoanhThu;
                ws.Cell(r, 3).Value = tong > 0 ? x.DoanhThu / tong : 0m;
                r++;
            }

            ws.Range(d + 1, 2, r - 1, 2).Style.NumberFormat.Format = DINH_DANG_SO;
            ws.Range(d + 1, 3, r - 1, 3).Style.NumberFormat.Format = "0.0%";
            HoanThienBang(ws, d, r - 1, 3);
        }

        private static void TaoSheetTonKho(XLWorkbook wb, List<TonKhoThapDto> ds)
        {
            var ws = wb.Worksheets.Add("Tồn kho thấp");
            int d = GhiTieuDe(ws, "SẢN PHẨM TỒN KHO THẤP (CẦN NHẬP THÊM)",
                              $"Tính đến thời điểm xuất: {DateTime.Now:dd/MM/yyyy HH:mm}");
            GhiTieuDeBang(ws, d, "Mã SP", "Tên sản phẩm", "Danh mục", "Tồn kho");

            if (ds.Count == 0) { GhiKhongCoDuLieu(ws, d + 1); return; }

            int r = d + 1;
            foreach (var x in ds)
            {
                ws.Cell(r, 1).Value = x.MaSP;
                ws.Cell(r, 2).Value = x.TenSP;
                ws.Cell(r, 3).Value = x.TenDM;
                ws.Cell(r, 4).Value = x.SoLuongTon;
                r++;
            }

            HoanThienBang(ws, d, r - 1, 4);
        }

        // =====================================================================
        // HÀM HỖ TRỢ ĐỊNH DẠNG
        // =====================================================================
        private static string KyBaoCao(DateTime tu, DateTime den)
            => $"Kỳ báo cáo: {tu:dd/MM/yyyy} - {den:dd/MM/yyyy}";

        /// <summary>Ghi tiêu đề (dòng 1) và dòng phụ (dòng 2). Trả về dòng bắt đầu của bảng.</summary>
        private static int GhiTieuDe(IXLWorksheet ws, string tieuDe, string dongPhu)
        {
            ws.Cell(1, 1).Value = tieuDe;
            ws.Cell(1, 1).Style.Font.Bold = true;
            ws.Cell(1, 1).Style.Font.FontSize = 14;

            ws.Cell(2, 1).Value = dongPhu;
            ws.Cell(2, 1).Style.Font.Italic = true;

            return 4;   // bảng bắt đầu từ dòng 4 (chừa dòng 3 trống)
        }

        private static void GhiTieuDeBang(IXLWorksheet ws, int dong, params string[] cacCot)
        {
            for (int i = 0; i < cacCot.Length; i++)
                ws.Cell(dong, i + 1).Value = cacCot[i];

            var vung = ws.Range(dong, 1, dong, cacCot.Length);
            vung.Style.Font.Bold = true;
            vung.Style.Font.FontColor = XLColor.White;
            vung.Style.Fill.BackgroundColor = MauTieuDe;
            vung.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        }

        /// <summary>Kẻ khung bảng và tự giãn độ rộng cột cho vừa nội dung.</summary>
        private static void HoanThienBang(IXLWorksheet ws, int dongTieuDe, int dongCuoi, int soCot)
        {
            var vung = ws.Range(dongTieuDe, 1, dongCuoi, soCot);
            vung.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            vung.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

            // Giãn từng cột cho vừa nội dung của bảng (chỉ tính từ dòng tiêu đề bảng trở xuống,
            // để dòng tiêu đề lớn ở trên cùng không làm cột A quá rộng)
            for (int c = 1; c <= soCot; c++)
                ws.Column(c).AdjustToContents(dongTieuDe, dongCuoi);
        }

        private static void GhiKhongCoDuLieu(IXLWorksheet ws, int dong)
        {
            ws.Cell(dong, 1).Value = "Không có dữ liệu trong khoảng đã chọn.";
            ws.Cell(dong, 1).Style.Font.Italic = true;
        }
    }
}