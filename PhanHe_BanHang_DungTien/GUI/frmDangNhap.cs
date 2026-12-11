using System;
using System.Drawing;
using System.Windows.Forms;
using QuanLyBanHang.BLL;

namespace QuanLyBanHang.GUI   // nếu các form khác của nhóm dùng namespace khác, sửa cho giống
{
    /// <summary>
    /// Màn hình đăng nhập. Đăng nhập đúng thì form đóng với DialogResult.OK,
    /// thông tin người dùng được lưu trong PhienDangNhap.
    /// </summary>
    public class frmDangNhap : Form
    {
        private const int SO_LAN_THU_TOI_DA = 5;

        private readonly AuthService _auth = new();
        private int _soLanSai = 0;

        private TextBox txtTenDangNhap = null!;
        private TextBox txtMatKhau = null!;
        private CheckBox chkHienMatKhau = null!;
        private Button btnDangNhap = null!;
        private Button btnThoat = null!;
        private Label lblLoi = null!;

        public frmDangNhap()
        {
            InitializeUI();
        }

        private void InitializeUI()
        {
            Text = "Đăng nhập hệ thống";
            ClientSize = new Size(380, 330);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Font = new Font("Segoe UI", 10F);

            var lblTieuDe = new Label
            {
                Text = "QUẢN LÝ BÁN HÀNG & KHO",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 102, 204),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(0, 20),
                Size = new Size(380, 36)
            };

            var lblTen = new Label { Text = "Tên đăng nhập", Location = new Point(40, 72), AutoSize = true };
            txtTenDangNhap = new TextBox { Location = new Point(40, 96), Width = 300, MaxLength = 50 };

            var lblMk = new Label { Text = "Mật khẩu", Location = new Point(40, 132), AutoSize = true };
            txtMatKhau = new TextBox
            {
                Location = new Point(40, 156),
                Width = 300,
                MaxLength = 100,
                UseSystemPasswordChar = true      // hiện dấu chấm thay vì chữ
            };

            chkHienMatKhau = new CheckBox { Text = "Hiện mật khẩu", Location = new Point(40, 192), AutoSize = true };
            chkHienMatKhau.CheckedChanged += (s, e) => txtMatKhau.UseSystemPasswordChar = !chkHienMatKhau.Checked;

            lblLoi = new Label
            {
                ForeColor = Color.Firebrick,
                Location = new Point(40, 222),
                Size = new Size(300, 40),
                Text = ""
            };

            btnDangNhap = new Button { Text = "Đăng nhập", Location = new Point(40, 270), Size = new Size(145, 36) };
            btnThoat = new Button { Text = "Thoát", Location = new Point(195, 270), Size = new Size(145, 36) };
            btnDangNhap.Click += BtnDangNhap_Click;
            btnThoat.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            Controls.AddRange(new Control[]
            {
                lblTieuDe, lblTen, txtTenDangNhap, lblMk, txtMatKhau,
                chkHienMatKhau, lblLoi, btnDangNhap, btnThoat
            });

            AcceptButton = btnDangNhap;   // nhấn Enter = Đăng nhập
            CancelButton = btnThoat;      // nhấn Esc = Thoát
            Shown += (s, e) => txtTenDangNhap.Focus();
        }

        private void BtnDangNhap_Click(object? sender, EventArgs e)
        {
            lblLoi.Text = "";

            try
            {
                Cursor = Cursors.WaitCursor;
                var taiKhoan = _auth.DangNhap(txtTenDangNhap.Text, txtMatKhau.Text);

                PhienDangNhap.BatDau(taiKhoan);   // ghi nhớ ai đang đăng nhập
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                _soLanSai++;
                lblLoi.Text = ex.InnerException != null
                    ? "Không kết nối được cơ sở dữ liệu.\n" + ex.InnerException.Message
                    : ex.Message;

                txtMatKhau.Clear();
                txtMatKhau.Focus();

                if (_soLanSai >= SO_LAN_THU_TOI_DA)
                {
                    MessageBox.Show($"Bạn đã nhập sai {SO_LAN_THU_TOI_DA} lần. Chương trình sẽ đóng.",
                        "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    DialogResult = DialogResult.Cancel;
                    Close();
                }
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }
    }
}