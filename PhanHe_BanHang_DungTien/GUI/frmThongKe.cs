using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using QuanLyBanHang.BLL;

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
        private Button btnThongKe = null!;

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
            Size = new Size(1000, 680);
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

            AcceptButton = btnThongKe; 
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
            btnThongKe = new Button { Text = "Thống kê", Width = 110, Height = 30, Margin = new Padding(15, 0, 0, 0) };
            btnThongKe.Click += BtnThongKe_Click;

            flow.Controls.Add(TaoNhan("Từ ngày:", 70));
            flow.Controls.Add(dtpTuNgay);
            flow.Controls.Add(TaoNhan("Đến ngày:", 80));
            flow.Controls.Add(dtpDenNgay);
            flow.Controls.Add(TaoNhan("Top SP:", 65));
            flow.Controls.Add(nudTop);
            flow.Controls.Add(btnThongKe);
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
            tabDoanhThu.Controls.Add(dgvDoanhThu);
            tabDoanhThu.Controls.Add(lblTongKy);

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
                string chiTiet = ex.InnerException?.Message ?? ex.Message;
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
            var ds = _service.DoanhThuTheoNgay(dtpTuNgay.Value, dtpDenNgay.Value);
            dgvDoanhThu.DataSource = ds;

            DatCot(dgvDoanhThu, "Ngay", "Ngày", "dd/MM/yyyy");
            DatCot(dgvDoanhThu, "SoHoaDon", "Số hóa đơn", "N0");
            DatCot(dgvDoanhThu, "DoanhThu", "Doanh thu (đ)", "N0");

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
}