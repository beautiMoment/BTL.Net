using System;
using System.Windows.Forms;
using QuanLyBanHang.BLL;
using QuanLyBanHang.DAL;

namespace QuanLyBanHang.GUI
{
    public partial class frmHoaDon : Form
    {
        private readonly AppDbContext _context = new AppDbContext();
        private readonly HoaDonService _service;

        public frmHoaDon()
        {
            InitializeComponent();
            _service = new HoaDonService(_context);

            this.Load += (s, e) =>
            {
                cboTrangThai.Items.AddRange(new[] { "Tất cả", "Đã thanh toán", "Đã hủy" });
                cboTrangThai.SelectedIndex = 0;
                dtpTuNgay.Value = DateTime.Today.AddMonths(-1);
                dtpDenNgay.Value = DateTime.Today;
                TaiDanhSachHoaDon();
            };

            btnLoc.Click += (s, e) => TaiDanhSachHoaDon();
            dgvHoaDon.CellClick += DgvHoaDon_CellClick;
            btnHuyHoaDon.Click += BtnHuyHoaDon_Click;
        }

        private void TaiDanhSachHoaDon()
        {
            dgvHoaDon.DataSource = _service.TimKiemHoaDon(
                dtpTuNgay.Value, dtpDenNgay.Value, txtTimKH.Text, cboTrangThai.Text);
            dgvChiTiet.DataSource = null;
        }

        private void DgvHoaDon_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            int maHD = Convert.ToInt32(dgvHoaDon.Rows[e.RowIndex].Cells["MaHD"].Value);
            dgvChiTiet.DataSource = _service.LayChiTietHoaDon(maHD);
        }

        private void BtnHuyHoaDon_Click(object? sender, EventArgs e)
        {
            if (dgvHoaDon.CurrentRow == null) return;
            int maHD = Convert.ToInt32(dgvHoaDon.CurrentRow.Cells["MaHD"].Value);

            if (MessageBox.Show($"Hủy hóa đơn #{maHD} sẽ hoàn trả lại tồn kho. Tiếp tục?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                _service.HuyHoaDon(maHD);
                MessageBox.Show("Đã hủy hóa đơn và hoàn kho thành công!");
                TaiDanhSachHoaDon();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtTimKH_TextChanged(object sender, EventArgs e)
        {

        }

        private void dtpDenNgay_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}