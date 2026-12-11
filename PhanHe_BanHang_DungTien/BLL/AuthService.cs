using System;
using System.Linq;
using System.Security.Cryptography;
using QuanLyBanHang.DAL;

namespace QuanLyBanHang.BLL
{
    /// <summary>
    /// Lưu "ai đang đăng nhập" trong lúc phần mềm chạy.
    /// Mọi form đều đọc được: PhienDangNhap.LaAdmin, PhienDangNhap.TaiKhoanHienTai...
    /// </summary>
    public static class PhienDangNhap
    {
        public static TaiKhoan? TaiKhoanHienTai { get; private set; }

        public static bool DaDangNhap => TaiKhoanHienTai != null;
        public static bool LaAdmin => TaiKhoanHienTai?.VaiTro == AuthService.VAI_TRO_ADMIN;

        public static void BatDau(TaiKhoan tk) => TaiKhoanHienTai = tk;
        public static void DangXuat() => TaiKhoanHienTai = null;
    }

    /// <summary>Xử lý đăng nhập. Mật khẩu được băm bằng PBKDF2, không bao giờ lưu dạng chữ thật.</summary>
    public class AuthService
    {
        public const string VAI_TRO_ADMIN = "Admin";
        public const string VAI_TRO_NHAN_VIEN = "NhanVien";
        private const string TRANG_THAI_HOAT_DONG = "Hoạt động";

        private const int SO_VONG_LAP = 100_000;
        private const int KICH_THUOC_SALT = 16;
        private const int KICH_THUOC_HASH = 32;

        /// <summary>
        /// Kiểm tra tên đăng nhập và mật khẩu.
        /// Trả về tài khoản nếu đúng; ném Exception với thông báo thân thiện nếu sai.
        /// </summary>
        public TaiKhoan DangNhap(string tenDangNhap, string matKhau)
        {
            tenDangNhap = (tenDangNhap ?? "").Trim();
            if (tenDangNhap.Length == 0 || string.IsNullOrEmpty(matKhau))
                throw new Exception("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.");

            using var db = new AppDbContext();

            // LINQ: tìm tài khoản theo tên đăng nhập
            var tk = db.Set<TaiKhoan>().FirstOrDefault(t => t.TenDangNhap == tenDangNhap);

            // Cố ý báo chung một câu để người ngoài không đoán được tên đăng nhập nào tồn tại
            if (tk == null || !KiemTraMatKhau(matKhau, tk.MatKhauHash))
                throw new Exception("Tên đăng nhập hoặc mật khẩu không đúng.");

            if (tk.TrangThai != TRANG_THAI_HOAT_DONG)
                throw new Exception("Tài khoản đang bị khóa. Vui lòng liên hệ quản trị viên.");

            return tk;
        }

        /// <summary>Băm mật khẩu, trả về chuỗi dạng "số vòng.salt.hash" (dùng khi tạo tài khoản mới).</summary>
        public static string BamMatKhau(string matKhau)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(KICH_THUOC_SALT);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(matKhau, salt, SO_VONG_LAP, HashAlgorithmName.SHA256, KICH_THUOC_HASH);
            return $"{SO_VONG_LAP}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
        }

        /// <summary>So sánh mật khẩu người dùng nhập với chuỗi hash đã lưu trong database.</summary>
        public static bool KiemTraMatKhau(string matKhau, string hashDaLuu)
        {
            try
            {
                var phan = hashDaLuu.Split('.');
                if (phan.Length != 3) return false;

                int soVong = int.Parse(phan[0]);
                byte[] salt = Convert.FromBase64String(phan[1]);
                byte[] hashGoc = Convert.FromBase64String(phan[2]);

                byte[] hashMoi = Rfc2898DeriveBytes.Pbkdf2(matKhau, salt, soVong, HashAlgorithmName.SHA256, hashGoc.Length);
                return CryptographicOperations.FixedTimeEquals(hashMoi, hashGoc);
            }
            catch
            {
                return false;   // chuỗi hash hỏng thì coi như sai mật khẩu
            }
        }
    }
}