using System;
using System.Windows.Forms;
using QuanLyBanHang.GUI;

namespace BaitaplonNet
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            //Application.Run(new frmKhachHang());
            //Application.Run(new QuanLyBanHang.GUI.frmThongKe());
            using (var dn = new QuanLyBanHang.GUI.frmDangNhap())
            {
                if (dn.ShowDialog() != DialogResult.OK) return;   // đăng nhập không thành công thì thoát
            }

            if (QuanLyBanHang.BLL.PhienDangNhap.LaAdmin)
                Application.Run(new QuanLyBanHang.GUI.frmMain());
            else
                MessageBox.Show("Bạn đăng nhập bằng tài khoản nhân viên: không có quyền xem thống kê.");
        }
    }
}