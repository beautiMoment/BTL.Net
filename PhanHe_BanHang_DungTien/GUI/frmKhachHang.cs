using System;
using System.Windows.Forms;
using QuanLyBanHang.BLL;
using QuanLyBanHang.DAL;

namespace QuanLyBanHang.GUI
{
    public partial class frmKhachHang : Form
    {
        private readonly AppDbContext _context = new AppDbContext();
        private readonly KhachHangService _service;
        private int _selectedMaKH = 0;

        public frmKhachHang()
        {
            InitializeComponent();
            _service = new KhachHangService(_context);

            this.Load += (s, e) => TaiDanhSach();
            txtTimKiem.TextChanged += (s, e) => TaiDanhSach(txtTimKiem.Text);
            dgvKhachHang.CellClick += DgvKhachHang_CellClick;
            btnThem.Click += BtnThem_Click;
            btnSua.Click += BtnSua_Click;
            btnXoa.Click += BtnXoa_Click;
            btnLamMoi.Click += (s, e) => LamMoi();
        }

        private void TaiDanhSach(string tuKhoa = "")
        {
            dgvKhachHang.DataSource = _service.TimKiem(tuKhoa);
            if (dgvKhachHang.Columns["HoaDons"] != null)
                dgvKhachHang.Columns["HoaDons"].Visible = false;
        }

        private void DgvKhachHang_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvKhachHang.Rows[e.RowIndex];
            _selectedMaKH = Convert.ToInt32(row.Cells["MaKH"].Value);
            txtHoTen.Text = row.Cells["HoTen"].Value?.ToString();
            txtSDT.Text = row.Cells["SoDienThoai"].Value?.ToString();
            txtDiaChi.Text = row.Cells["DiaChi"].Value?.ToString();
        }

        private void BtnThem_Click(object? sender, EventArgs e)
        {
            try
            {
                _service.Them(new KhachHang
                {
                    HoTen = txtHoTen.Text,
                    SoDienThoai = txtSDT.Text,
                    DiaChi = txtDiaChi.Text
                });
                MessageBox.Show("Thêm khách hàng thành công!", "Thông báo");
                LamMoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnSua_Click(object? sender, EventArgs e)
        {
            if (_selectedMaKH == 0) { MessageBox.Show("Vui lòng chọn khách hàng cần sửa."); return; }
            try
            {
                _service.Sua(new KhachHang
                {
                    MaKH = _selectedMaKH,
                    HoTen = txtHoTen.Text,
                    SoDienThoai = txtSDT.Text,
                    DiaChi = txtDiaChi.Text
                });
                MessageBox.Show("Cập nhật thành công!", "Thông báo");
                LamMoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnXoa_Click(object? sender, EventArgs e)
        {
            if (_selectedMaKH == 0) { MessageBox.Show("Vui lòng chọn khách hàng cần xóa."); return; }
            if (MessageBox.Show("Bạn có chắc muốn xóa khách hàng này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                _service.Xoa(_selectedMaKH);
                MessageBox.Show("Đã xóa khách hàng!", "Thông báo");
                LamMoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LamMoi()
        {
            _selectedMaKH = 0;
            txtHoTen.Clear();
            txtSDT.Clear();
            txtDiaChi.Clear();
            txtTimKiem.Clear();
            TaiDanhSach();
        }
    }
}
