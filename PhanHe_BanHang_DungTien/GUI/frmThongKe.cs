using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using QuanLyBanHang.BLL;
using QuanLyBanHang.DTO;

namespace QuanLyBanHang.GUI   // nếu các form khác của nhóm dùng namespace khác, sửa cho giống
{
    /// <summary>
    /// Màn hình thống kê doanh thu và tồn kho.
    /// Giao diện được dựng bằng code trong InitializeUI() nên không cần kéo thả.
    /// Form chỉ HIỂN THỊ: mọi truy vấn LINQ nằm trong ThongKeService (lớp BLL).
    /// </summary>
    public class frmThongKe : Form
    {
        private readonly ThongKeService _service = new();
        private static readonly CultureInfo VN = new("vi-VN");

        // Bộ lọc
        private DateTimePicker dtpTuNgay = null!;
        private DateTimePicker dtpDenNgay = null!;
        private NumericUpDown nudTop = null!;
        private ComboBox cboKieu = null!;
        private BieuDoCot bieuDo = null!;
        private Button btnThongKe = null!;
        private Button btnXuatExcel = null!;

        // 4 thẻ KPI
        private Label lblKpiDoanhThu = null!;
        private Label lblKpiSoHoaDon = null!;
        private Label lblKpiSoSanPham = null!;
        private Label lblKpiSapHet = null!;

        // Các bảng dữ liệu
        private DataGridView dgvDoanhThu = null!;
        private DataGridView dgvTopSanPham = null!;
        private DataGridView dgvDanhMuc = null!;
        private DataGridView dgvTonKho = null!;
        private Label lblTongKy = null!;

        public frmThongKe()
        {
            InitializeUI();
            Load += frmThongKe_Load;
        }

        // =====================================================================
        // 1) DỰNG GIAO DIỆN
        // =====================================================================
        private void InitializeUI()
        {
            Text = "Thống kê doanh thu & tồn kho";
            Size = new Size(1150, 720);
            MinimumSize = new Size(850, 550);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 10F);

            // Khung chia 3 hàng: bộ lọc | thẻ KPI | các tab
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3 };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 95));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            Controls.Add(layout);

            layout.Controls.Add(TaoThanhLoc(), 0, 0);
            layout.Controls.Add(TaoKhuKpi(), 0, 1);
            layout.Controls.Add(TaoCacTab(), 0, 2);

            AcceptButton = btnThongKe; // nhấn Enter = bấm nút Thống kê
        }

        private Control TaoThanhLoc()
        {
            var flow = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(8, 8, 0, 0) };

            dtpTuNgay = new DateTimePicker
            {
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd/MM/yyyy",
                Width = 120,
                Value = DateTime.Today.AddDays(-30)
            };
            dtpDenNgay = new DateTimePicker
            {
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd/MM/yyyy",
                Width = 120,
                Value = DateTime.Today
            };
            nudTop = new NumericUpDown { Minimum = 1, Maximum = 50, Value = 5, Width = 60 };
            cboKieu = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 110 };
            cboKieu.Items.AddRange(new object[] { "Theo ngày", "Theo tháng", "Theo năm" });
            cboKieu.SelectedIndex = 0;
            cboKieu.SelectedIndexChanged += (s, e) => ThongKeTatCa();
            btnThongKe = new Button { Text = "Thống kê", Width = 110, Height = 30, Margin = new Padding(15, 0, 0, 0) };
            btnThongKe.Click += BtnThongKe_Click;
            btnXuatExcel = new Button { Text = "Xuất Excel", Width = 110, Height = 30, Margin = new Padding(8, 0, 0, 0) };
            btnXuatExcel.Click += BtnXuatExcel_Click;

            flow.Controls.Add(TaoNhan("Từ ngày:", 70));
            flow.Controls.Add(dtpTuNgay);
            flow.Controls.Add(TaoNhan("Đến ngày:", 80));
            flow.Controls.Add(dtpDenNgay);
            flow.Controls.Add(TaoNhan("Xem theo:", 75));
            flow.Controls.Add(cboKieu);
            flow.Controls.Add(TaoNhan("Top SP:", 65));
            flow.Controls.Add(nudTop);
            flow.Controls.Add(btnThongKe);
            flow.Controls.Add(btnXuatExcel);
            return flow;
        }

        private static Label TaoNhan(string text, int width) => new()
        {
            Text = text,
            Width = width,
            Height = 28,
            TextAlign = ContentAlignment.MiddleLeft,
            Margin = new Padding(10, 0, 0, 0)
        };

        private Control TaoKhuKpi()
        {
            var flow = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(5, 5, 0, 0) };
            flow.Controls.Add(TaoTheKpi("Tổng doanh thu (đ)", out lblKpiDoanhThu));
            flow.Controls.Add(TaoTheKpi("Số hóa đơn đã thanh toán", out lblKpiSoHoaDon));
            flow.Controls.Add(TaoTheKpi("Số sản phẩm", out lblKpiSoSanPham));
            flow.Controls.Add(TaoTheKpi("Mặt hàng sắp hết (≤ 5)", out lblKpiSapHet));
            return flow;
        }

        private static Panel TaoTheKpi(string tieuDe, out Label lblGiaTri)
        {
            var the = new Panel
            {
                Width = 232,
                Height = 78,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                Margin = new Padding(5)
            };
            lblGiaTri = new Label
            {
                Text = "0",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 102, 204),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(8, 0, 0, 0)
            };
            var lblTieuDe = new Label
            {
                Text = tieuDe,
                Dock = DockStyle.Top,
                Height = 28,
                ForeColor = Color.DimGray,
                Padding = new Padding(8, 6, 0, 0)
            };
            the.Controls.Add(lblGiaTri);   // control Fill thêm trước,
            the.Controls.Add(lblTieuDe);   // control Top thêm sau
            return the;
        }

        private Control TaoCacTab()
        {
            var tabs = new TabControl { Dock = DockStyle.Fill };

            // Tab 1: Doanh thu theo ngày (có dòng tổng ở dưới)
            var tabDoanhThu = new TabPage("Doanh thu theo ngày");
            dgvDoanhThu = TaoBang();
            lblTongKy = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 34,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(6, 0, 0, 0)
            };
            bieuDo = new BieuDoCot { Dock = DockStyle.Top, Height = 240 };
            tabDoanhThu.Controls.Add(dgvDoanhThu);   // control Fill thêm trước
            tabDoanhThu.Controls.Add(bieuDo);        // rồi control Top
            tabDoanhThu.Controls.Add(lblTongKy);     // rồi control Bottom

            // Tab 2: Top sản phẩm bán chạy
            var tabTop = new TabPage("Top sản phẩm bán chạy");
            dgvTopSanPham = TaoBang();
            tabTop.Controls.Add(dgvTopSanPham);

            // Tab 3: Doanh thu theo danh mục
            var tabDanhMuc = new TabPage("Doanh thu theo danh mục");
            dgvDanhMuc = TaoBang();
            tabDanhMuc.Controls.Add(dgvDanhMuc);

            // Tab 4: Tồn kho thấp
            var tabTonKho = new TabPage("Tồn kho thấp");
            dgvTonKho = TaoBang();
            tabTonKho.Controls.Add(dgvTonKho);

            tabs.TabPages.AddRange(new[] { tabDoanhThu, tabTop, tabDanhMuc, tabTonKho });
            return tabs;
        }

        private static DataGridView TaoBang()
        {
            var dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None
            };
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            return dgv;
        }

        // =====================================================================
        // 2) SỰ KIỆN
        // =====================================================================
        private void frmThongKe_Load(object? sender, EventArgs e) => ThongKeTatCa();

        private void BtnThongKe_Click(object? sender, EventArgs e) => ThongKeTatCa();

        /// <summary>Chọn nơi lưu rồi xuất báo cáo (cùng bộ lọc đang chọn) ra file Excel.</summary>
        private void BtnXuatExcel_Click(object? sender, EventArgs e)
        {
            if (dtpTuNgay.Value.Date > dtpDenNgay.Value.Date)
            {
                MessageBox.Show("'Từ ngày' không được lớn hơn 'Đến ngày'.", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var hopLuu = new SaveFileDialog
            {
                Title = "Lưu báo cáo thống kê",
                Filter = "Excel Workbook (*.xlsx)|*.xlsx",
                FileName = $"BaoCaoThongKe_{DateTime.Now:yyyyMMdd_HHmm}.xlsx"
            };
            if (hopLuu.ShowDialog() != DialogResult.OK) return;

            try
            {
                Cursor = Cursors.WaitCursor;
                var kieu = (KieuThongKe)Math.Max(0, cboKieu.SelectedIndex);
                new BaoCaoExcelService().XuatBaoCao(hopLuu.FileName, dtpTuNgay.Value,
                                                    dtpDenNgay.Value, kieu, (int)nudTop.Value);
                Cursor = Cursors.Default;

                var moFile = MessageBox.Show("Xuất báo cáo thành công.\nBạn có muốn mở file ngay không?",
                    "Thành công", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (moFile == DialogResult.Yes)
                    Process.Start(new ProcessStartInfo(hopLuu.FileName) { UseShellExecute = true });
            }
            catch (IOException)
            {
                MessageBox.Show("Không ghi được file. Có thể file đang mở trong Excel hoặc chương trình khác.\n" +
                                "Hãy đóng file đó (hoặc chọn tên khác) rồi thử lại.",
                    "Lỗi ghi file", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                string chiTiet = ex.Message + (ex.InnerException != null ? "\n-> " + ex.InnerException.Message : "");
                MessageBox.Show("Không thể xuất báo cáo.\n\nChi tiết: " + chiTiet,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        /// <summary>Kiểm tra bộ lọc rồi tải lại toàn bộ số liệu.</summary>
        private void ThongKeTatCa()
        {
            // Validate: ngày bắt đầu không được sau ngày kết thúc
            if (dtpTuNgay.Value.Date > dtpDenNgay.Value.Date)
            {
                MessageBox.Show("'Từ ngày' không được lớn hơn 'Đến ngày'.", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Cursor = Cursors.WaitCursor;
                TaiTongQuan();
                TaiDoanhThu();
                TaiTopSanPham();
                TaiDanhMuc();
                TaiTonKho();
            }
            catch (Exception ex)
            {
                // Bắt lỗi (ví dụ mất kết nối SQL Server) để ứng dụng không bị crash
                string chiTiet = ex.Message + (ex.InnerException != null ? "\n-> " + ex.InnerException.Message : "");
                MessageBox.Show("Không thể tải dữ liệu thống kê.\n\nChi tiết: " + chiTiet,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        // =====================================================================
        // 3) TẢI DỮ LIỆU (gọi ThongKeService rồi đổ vào bảng)
        // =====================================================================
        private void TaiTongQuan()
        {
            var tq = _service.LayTongQuan();
            lblKpiDoanhThu.Text = tq.TongDoanhThu.ToString("N0", VN);
            lblKpiSoHoaDon.Text = tq.SoHoaDonThanhCong.ToString("N0", VN);
            lblKpiSoSanPham.Text = tq.SoSanPham.ToString("N0", VN);
            lblKpiSapHet.Text = tq.SoSapHetHang.ToString("N0", VN);
        }

        private void TaiDoanhThu()
        {
            var kieu = (KieuThongKe)Math.Max(0, cboKieu.SelectedIndex);
            string tenKy = kieu == KieuThongKe.Thang ? "Tháng" : kieu == KieuThongKe.Nam ? "Năm" : "Ngày";

            var ds = _service.DoanhThuTheoKy(dtpTuNgay.Value, dtpDenNgay.Value, kieu);
            dgvDoanhThu.DataSource = ds;

            DatCot(dgvDoanhThu, "Nhan", tenKy);
            DatCot(dgvDoanhThu, "SoHoaDon", "Số hóa đơn", "N0");
            DatCot(dgvDoanhThu, "DoanhThu", "Doanh thu (đ)", "N0");
            var cotMoc = dgvDoanhThu.Columns["MocThoiGian"];
            if (cotMoc != null)
                cotMoc.Visible = false;   // cột chỉ dùng để sắp xếp

            // Vẽ biểu đồ cột từ cùng dữ liệu
            bieuDo.DatDuLieu(ds.Select(x => (x.Nhan, x.DoanhThu)).ToList(),
                             $"Doanh thu theo {tenKy.ToLower()} (đ)");

            lblTongKy.Text = $"Tổng doanh thu trong kỳ: {ds.Sum(x => x.DoanhThu).ToString("N0", VN)} đ" +
                             $"   |   Số hóa đơn: {ds.Sum(x => x.SoHoaDon).ToString("N0", VN)}";
        }

        private void TaiTopSanPham()
        {
            var ds = _service.TopSanPhamBanChay(dtpTuNgay.Value, dtpDenNgay.Value, (int)nudTop.Value);
            dgvTopSanPham.DataSource = ds;

            DatCot(dgvTopSanPham, "MaSP", "Mã SP");
            DatCot(dgvTopSanPham, "TenSP", "Tên sản phẩm");
            DatCot(dgvTopSanPham, "SoLuongBan", "Số lượng bán", "N0");
            DatCot(dgvTopSanPham, "DoanhThu", "Doanh thu (đ)", "N0");
        }

        private void TaiDanhMuc()
        {
            var ds = _service.DoanhThuTheoDanhMuc(dtpTuNgay.Value, dtpDenNgay.Value);
            dgvDanhMuc.DataSource = ds;

            DatCot(dgvDanhMuc, "TenDM", "Danh mục");
            DatCot(dgvDanhMuc, "DoanhThu", "Doanh thu (đ)", "N0");
        }

        private void TaiTonKho()
        {
            var ds = _service.SanPhamTonKhoThap();
            dgvTonKho.DataSource = ds;

            DatCot(dgvTonKho, "MaSP", "Mã SP");
            DatCot(dgvTonKho, "TenSP", "Tên sản phẩm");
            DatCot(dgvTonKho, "TenDM", "Danh mục");
            DatCot(dgvTonKho, "SoLuongTon", "Tồn kho", "N0");
        }

        /// <summary>Đặt tiêu đề tiếng Việt và định dạng số/ngày cho một cột.</summary>
        private static void DatCot(DataGridView dgv, string tenCot, string tieuDe, string? dinhDang = null)
        {
            var cot = dgv.Columns[tenCot];
            if (cot == null) return;

            cot.HeaderText = tieuDe;
            if (dinhDang != null)
            {
                cot.DefaultCellStyle.Format = dinhDang;
                cot.DefaultCellStyle.FormatProvider = VN;
                if (dinhDang == "N0")
                    cot.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }
    }
    /// <summary>
    /// Biểu đồ cột tự vẽ bằng GDI+ (không cần cài thêm thư viện nào).
    /// Dùng: bieuDo.DatDuLieu(danhSach, "Tiêu đề").
    /// </summary>
    public class BieuDoCot : Control
    {
        private static readonly CultureInfo VN = new("vi-VN");
        private List<(string Nhan, decimal GiaTri)> _du = new();
        private string _tieuDe = "";

        public BieuDoCot()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Color.White;
        }

        public void DatDuLieu(List<(string Nhan, decimal GiaTri)> ds, string tieuDe)
        {
            _du = ds;
            _tieuDe = tieuDe;
            Invalidate();
        }

        // 1.250.000 -> "1,3 tr", 45.000 -> "45 k"
        private static string RutGon(decimal v)
        {
            if (v >= 1_000_000m) return (v / 1_000_000m).ToString("0.#", VN) + " tr";
            if (v >= 1_000m) return (v / 1_000m).ToString("0.#", VN) + " k";
            return v.ToString("N0", VN);
        }

        // Làm tròn trục Y lên một mốc "đẹp" (1, 2, 2.5, 5, 10 x lũy thừa của 10)
        private static decimal MocDep(decimal max)
        {
            double m = (double)max;
            double luyThua = Math.Pow(10, Math.Floor(Math.Log10(m)));
            double[] buoc = { 1, 2, 2.5, 5, 10 };
            foreach (var b in buoc)
                if (b * luyThua >= m) return (decimal)(b * luyThua);
            return (decimal)(10 * luyThua);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using var fTieuDe = new Font("Segoe UI", 10F, FontStyle.Bold);
            using var fNho = new Font("Segoe UI", 8.5F);
            g.DrawString(_tieuDe, fTieuDe, Brushes.Black, 8, 4);

            if (_du.Count == 0)
            {
                const string tb = "Không có dữ liệu trong khoảng đã chọn";
                var kt = g.MeasureString(tb, Font);
                g.DrawString(tb, Font, Brushes.Gray, (Width - kt.Width) / 2, (Height - kt.Height) / 2);
                return;
            }

            int trai = 62, phai = 16, tren = 34, duoi = 30;
            var vung = new Rectangle(trai, tren, Width - trai - phai, Height - tren - duoi);
            if (vung.Width <= 0 || vung.Height <= 0) return;

            decimal max = _du.Max(x => x.GiaTri);
            decimal maxY = max > 0 ? MocDep(max) : 1;

            // Lưới ngang + nhãn trục Y
            using var penLuoi = new Pen(Color.Gainsboro);
            var canPhai = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center };
            for (int i = 0; i <= 4; i++)
            {
                float y = vung.Bottom - vung.Height * i / 4f;
                g.DrawLine(penLuoi, vung.Left, y, vung.Right, y);
                g.DrawString(RutGon(maxY * i / 4), fNho, Brushes.DimGray,
                             new RectangleF(0, y - 9, trai - 6, 18), canPhai);
            }

            // Các cột
            float slot = vung.Width / (float)_du.Count;
            float rong = Math.Min(slot * 0.6f, 70f);
            float nhanRong = _du.Max(x => g.MeasureString(x.Nhan, fNho).Width) + 8;
            int buocNhan = Math.Max(1, (int)Math.Ceiling(nhanRong / slot));   // bớt nhãn khi quá dày

            using var brushCot = new SolidBrush(Color.FromArgb(0, 102, 204));
            var giua = new StringFormat { Alignment = StringAlignment.Center };

            for (int i = 0; i < _du.Count; i++)
            {
                float x = vung.Left + slot * i + (slot - rong) / 2;
                float cao = (float)(_du[i].GiaTri / maxY) * vung.Height;
                var cot = new RectangleF(x, vung.Bottom - cao, rong, cao);
                g.FillRectangle(brushCot, cot);

                if (rong >= 28 || _du.Count <= 12)
                    g.DrawString(RutGon(_du[i].GiaTri), fNho, Brushes.Black,
                                 new RectangleF(x - 20, cot.Top - 16, rong + 40, 16), giua);

                if (i % buocNhan == 0)
                    g.DrawString(_du[i].Nhan, fNho, Brushes.DimGray,
                                 new RectangleF(vung.Left + slot * i - 10, vung.Bottom + 4, slot + 20, 18), giua);
            }

            g.DrawLine(Pens.Gray, vung.Left, vung.Bottom, vung.Right, vung.Bottom);
        }
    }
}