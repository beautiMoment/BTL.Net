#nullable disable
namespace QuanLyBanHang.GUI
{
    partial class frmHoaDon
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            label1 = new Label();
            dtpTuNgay = new DateTimePicker();
            label2 = new Label();
            dtpDenNgay = new DateTimePicker();
            label3 = new Label();
            txtTimKH = new TextBox();
            label4 = new Label();
            cboTrangThai = new ComboBox();
            btnLoc = new Button();
            btnHuyHoaDon = new Button();
            label5 = new Label();
            dgvHoaDon = new DataGridView();
            label6 = new Label();
            dgvChiTiet = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvHoaDon).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(20, 22);
            label1.Name = "label1";
            label1.Size = new Size(65, 20);
            label1.TabIndex = 13;
            label1.Text = "Từ ngày:";
            // 
            // dtpTuNgay
            // 
            dtpTuNgay.Format = DateTimePickerFormat.Short;
            dtpTuNgay.Location = new Point(89, 17);
            dtpTuNgay.Name = "dtpTuNgay";
            dtpTuNgay.Size = new Size(115, 27);
            dtpTuNgay.TabIndex = 12;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(210, 22);
            label2.Name = "label2";
            label2.Size = new Size(75, 20);
            label2.TabIndex = 11;
            label2.Text = "Đến ngày:";
            // 
            // dtpDenNgay
            // 
            dtpDenNgay.Format = DateTimePickerFormat.Short;
            dtpDenNgay.Location = new Point(291, 19);
            dtpDenNgay.Name = "dtpDenNgay";
            dtpDenNgay.Size = new Size(115, 27);
            dtpDenNgay.TabIndex = 10;
            dtpDenNgay.ValueChanged += dtpDenNgay_ValueChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(405, 22);
            label3.Name = "label3";
            label3.Size = new Size(89, 20);
            label3.TabIndex = 9;
            label3.Text = "Khách hàng:";
            // 
            // txtTimKH
            // 
            txtTimKH.Location = new Point(489, 19);
            txtTimKH.Name = "txtTimKH";
            txtTimKH.Location = new System.Drawing.Point(495, 19);
            txtTimKH.Size = new System.Drawing.Size(135, 23);
            txtTimKH.TabIndex = 8;
            txtTimKH.TextChanged += txtTimKH_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(645, 22);
            label4.Name = "label4";
            label4.Size = new Size(78, 20);
            label4.TabIndex = 7;
            label4.Text = "Trạng thái:";
            // 
            // cboTrangThai
            // 
            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai.Location = new Point(715, 19);
            cboTrangThai.Name = "cboTrangThai";
            cboTrangThai.Size = new Size(120, 28);
            cboTrangThai.TabIndex = 6;
            // 
            // btnLoc
            // 
            btnLoc.Location = new Point(20, 55);
            btnLoc.Name = "btnLoc";
            btnLoc.Size = new Size(120, 30);
            btnLoc.TabIndex = 5;
            btnLoc.Text = "Lọc / Tìm kiếm";
            // 
            // btnHuyHoaDon
            // 
            btnHuyHoaDon.Location = new Point(705, 55);
            btnHuyHoaDon.Name = "btnHuyHoaDon";
            btnHuyHoaDon.Size = new Size(130, 30);
            btnHuyHoaDon.TabIndex = 4;
            btnHuyHoaDon.Text = "Hủy hóa đơn";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            label5.Location = new Point(20, 98);
            label5.Name = "label5";
            label5.Size = new Size(492, 21);
            label5.TabIndex = 3;
            label5.Text = "Danh sách hóa đơn (Click vào 1 dòng để xem chi tiết bên dưới):";
            // 
            // dgvHoaDon
            // 
            dgvHoaDon.AllowUserToAddRows = false;
            dgvHoaDon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHoaDon.ColumnHeadersHeight = 29;
            dgvHoaDon.Location = new Point(20, 122);
            dgvHoaDon.Name = "dgvHoaDon";
            dgvHoaDon.ReadOnly = true;
            dgvHoaDon.RowHeadersWidth = 51;
            dgvHoaDon.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHoaDon.Size = new Size(815, 180);
            dgvHoaDon.TabIndex = 2;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            label6.Location = new Point(20, 315);
            label6.Name = "label6";
            label6.Size = new Size(260, 21);
            label6.TabIndex = 1;
            label6.Text = "Chi tiết sản phẩm trong hóa đơn:";
            // 
            // dgvChiTiet
            // 
            dgvChiTiet.AllowUserToAddRows = false;
            dgvChiTiet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChiTiet.ColumnHeadersHeight = 29;
            dgvChiTiet.Location = new Point(20, 338);
            dgvChiTiet.Name = "dgvChiTiet";
            dgvChiTiet.ReadOnly = true;
            dgvChiTiet.RowHeadersWidth = 51;
            dgvChiTiet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvChiTiet.Size = new Size(815, 180);
            dgvChiTiet.TabIndex = 0;
            // 
            // frmHoaDon
            // 
            ClientSize = new Size(855, 535);
            Controls.Add(dgvChiTiet);
            Controls.Add(label6);
            Controls.Add(dgvHoaDon);
            Controls.Add(label5);
            Controls.Add(btnHuyHoaDon);
            Controls.Add(btnLoc);
            Controls.Add(cboTrangThai);
            Controls.Add(label4);
            Controls.Add(txtTimKH);
            Controls.Add(label3);
            Controls.Add(dtpDenNgay);
            Controls.Add(label2);
            Controls.Add(dtpTuNgay);
            Controls.Add(label1);
            Name = "frmHoaDon";
            Text = "Tra Cứu & Quản Lý Hóa Đơn";
            ((System.ComponentModel.ISupportInitialize)dgvHoaDon).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtTimKH;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cboTrangThai;
        private System.Windows.Forms.Button btnLoc;
        private System.Windows.Forms.Button btnHuyHoaDon;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DataGridView dgvHoaDon;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.DataGridView dgvChiTiet;
    }
}