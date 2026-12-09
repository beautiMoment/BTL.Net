#nullable disable
namespace QuanLyBanHang.GUI
{
    partial class frmBanHang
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
            cboKhachHang = new System.Windows.Forms.ComboBox();
            label2 = new System.Windows.Forms.Label();
            cboSanPham = new System.Windows.Forms.ComboBox();
            lblTonKho = new System.Windows.Forms.Label();
            lblDonGia = new System.Windows.Forms.Label();
            label3 = new System.Windows.Forms.Label();
            numSoLuong = new System.Windows.Forms.NumericUpDown();
            btnThemVaoGio = new System.Windows.Forms.Button();
            btnXoaKhoiGio = new System.Windows.Forms.Button();
            dgvGioHang = new System.Windows.Forms.DataGridView();
            lblTongTien = new System.Windows.Forms.Label();
            btnThanhToan = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)numSoLuong).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvGioHang).BeginInit();
            SuspendLayout();

            label1.AutoSize = true;
            label1.Location = new System.Drawing.Point(25, 25);
            label1.Text = "Khách hàng:";

            cboKhachHang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboKhachHang.Location = new System.Drawing.Point(110, 22);
            cboKhachHang.Size = new System.Drawing.Size(240, 23);

            label2.AutoSize = true;
            label2.Location = new System.Drawing.Point(25, 65);
            label2.Text = "Sản phẩm:";

            cboSanPham.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboSanPham.Location = new System.Drawing.Point(110, 62);
            cboSanPham.Size = new System.Drawing.Size(240, 23);

            lblTonKho.AutoSize = true;
            lblTonKho.Location = new System.Drawing.Point(375, 25);
            lblTonKho.Text = "Tồn kho: 0";

            lblDonGia.AutoSize = true;
            lblDonGia.Location = new System.Drawing.Point(375, 65);
            lblDonGia.Text = "Đơn giá: 0 VNĐ";

            label3.AutoSize = true;
            label3.Location = new System.Drawing.Point(25, 105);
            label3.Text = "Số lượng:";

            numSoLuong.Location = new System.Drawing.Point(110, 103);
            numSoLuong.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numSoLuong.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numSoLuong.Size = new System.Drawing.Size(90, 23);
            numSoLuong.Value = new decimal(new int[] { 1, 0, 0, 0 });

            btnThemVaoGio.Location = new System.Drawing.Point(220, 100);
            btnThemVaoGio.Size = new System.Drawing.Size(130, 30);
            btnThemVaoGio.Text = "Thêm vào giỏ";

            btnXoaKhoiGio.Location = new System.Drawing.Point(375, 100);
            btnXoaKhoiGio.Size = new System.Drawing.Size(130, 30);
            btnXoaKhoiGio.Text = "Xóa khỏi giỏ";

            dgvGioHang.AllowUserToAddRows = false;
            dgvGioHang.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvGioHang.Location = new System.Drawing.Point(25, 145);
            dgvGioHang.ReadOnly = true;
            dgvGioHang.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvGioHang.Size = new System.Drawing.Size(740, 260);

            lblTongTien.AutoSize = true;
            lblTongTien.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            lblTongTien.Location = new System.Drawing.Point(25, 425);
            lblTongTien.Text = "Tổng tiền: 0 VNĐ";

            btnThanhToan.Location = new System.Drawing.Point(615, 420);
            btnThanhToan.Size = new System.Drawing.Size(150, 38);
            btnThanhToan.Text = "Thanh toán";

            ClientSize = new System.Drawing.Size(790, 480);
            Controls.Add(btnThanhToan);
            Controls.Add(lblTongTien);
            Controls.Add(dgvGioHang);
            Controls.Add(btnXoaKhoiGio);
            Controls.Add(btnThemVaoGio);
            Controls.Add(numSoLuong);
            Controls.Add(label3);
            Controls.Add(lblDonGia);
            Controls.Add(lblTonKho);
            Controls.Add(cboSanPham);
            Controls.Add(label2);
            Controls.Add(cboKhachHang);
            Controls.Add(label1);
            Text = "Tạo Hóa Đơn Bán Hàng";
            ((System.ComponentModel.ISupportInitialize)numSoLuong).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvGioHang).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cboKhachHang;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cboSanPham;
        private System.Windows.Forms.Label lblTonKho;
        private System.Windows.Forms.Label lblDonGia;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown numSoLuong;
        private System.Windows.Forms.Button btnThemVaoGio;
        private System.Windows.Forms.Button btnXoaKhoiGio;
        private System.Windows.Forms.DataGridView dgvGioHang;
        private System.Windows.Forms.Label lblTongTien;
        private System.Windows.Forms.Button btnThanhToan;
    }
}