#nullable disable
namespace QuanLyBanHang.GUI
{
    partial class frmKhachHang
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            label1 = new System.Windows.Forms.Label();
            txtHoTen = new System.Windows.Forms.TextBox();
            label2 = new System.Windows.Forms.Label();
            txtSDT = new System.Windows.Forms.TextBox();
            label3 = new System.Windows.Forms.Label();
            txtDiaChi = new System.Windows.Forms.TextBox();
            label4 = new System.Windows.Forms.Label();
            txtTimKiem = new System.Windows.Forms.TextBox();
            btnThem = new System.Windows.Forms.Button();
            btnSua = new System.Windows.Forms.Button();
            btnXoa = new System.Windows.Forms.Button();
            btnLamMoi = new System.Windows.Forms.Button();
            dgvKhachHang = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvKhachHang).BeginInit();
            SuspendLayout();

            label1.AutoSize = true;
            label1.Location = new System.Drawing.Point(25, 25);
            label1.Text = "Họ tên:";

            txtHoTen.Location = new System.Drawing.Point(115, 22);
            txtHoTen.Size = new System.Drawing.Size(230, 23);

            label2.AutoSize = true;
            label2.Location = new System.Drawing.Point(380, 25);
            label2.Text = "Số điện thoại:";

            txtSDT.Location = new System.Drawing.Point(475, 22);
            txtSDT.Size = new System.Drawing.Size(210, 23);

            label3.AutoSize = true;
            label3.Location = new System.Drawing.Point(25, 65);
            label3.Text = "Địa chỉ:";

            txtDiaChi.Location = new System.Drawing.Point(115, 62);
            txtDiaChi.Size = new System.Drawing.Size(570, 23);

            btnThem.Location = new System.Drawing.Point(115, 102);
            btnThem.Size = new System.Drawing.Size(95, 30);
            btnThem.Text = "Thêm";

            btnSua.Location = new System.Drawing.Point(225, 102);
            btnSua.Size = new System.Drawing.Size(95, 30);
            btnSua.Text = "Sửa";

            btnXoa.Location = new System.Drawing.Point(335, 102);
            btnXoa.Size = new System.Drawing.Size(95, 30);
            btnXoa.Text = "Xóa";

            btnLamMoi.Location = new System.Drawing.Point(445, 102);
            btnLamMoi.Size = new System.Drawing.Size(95, 30);
            btnLamMoi.Text = "Làm mới";

            label4.AutoSize = true;
            label4.Location = new System.Drawing.Point(25, 152);
            label4.Text = "Tìm kiếm:";

            txtTimKiem.Location = new System.Drawing.Point(115, 149);
            txtTimKiem.PlaceholderText = "Nhập họ tên hoặc SĐT...";
            txtTimKiem.Size = new System.Drawing.Size(570, 23);

            dgvKhachHang.AllowUserToAddRows = false;
            dgvKhachHang.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvKhachHang.Location = new System.Drawing.Point(25, 190);
            dgvKhachHang.ReadOnly = true;
            dgvKhachHang.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvKhachHang.Size = new System.Drawing.Size(740, 260);

            ClientSize = new System.Drawing.Size(790, 475);
            Controls.Add(dgvKhachHang);
            Controls.Add(txtTimKiem);
            Controls.Add(label4);
            Controls.Add(btnLamMoi);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(btnThem);
            Controls.Add(txtDiaChi);
            Controls.Add(label3);
            Controls.Add(txtSDT);
            Controls.Add(label2);
            Controls.Add(txtHoTen);
            Controls.Add(label1);
            Text = "Quản Lý Khách Hàng";
            ((System.ComponentModel.ISupportInitialize)dgvKhachHang).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtSDT;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtDiaChi;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.DataGridView dgvKhachHang;
    }
}