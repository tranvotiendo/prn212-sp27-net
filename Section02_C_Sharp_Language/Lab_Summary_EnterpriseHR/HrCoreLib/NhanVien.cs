namespace HrCoreLib
{
    /// <summary>
    /// Đại diện cho hồ sơ một nhân viên trong hệ thống EnterpriseHR.
    /// Minh họa kiến trúc Class chuẩn C#: private field _camelCase, Constructor, Method và vùng nhớ Heap.
    /// </summary>
    public class NhanVien
    {
        // Quy ước đặt tên của Microsoft: private instance field có dấu gạch dưới (_camelCase)
        // giúp phân biệt rõ với tham số hoặc biến cục bộ (camelCase), không cần viết 'this.'.
        private string _maNv;
        private string _hoTen;
        private int _namVaoLam;
        private double _luongCoBan;

        // Giữ public để minh họa 2 biến tham chiếu cùng trỏ vào 1 object trên Heap (Chuyên đề 6 - Aliasing).
        public double DiemHieuSuat;

        /// <summary>
        /// Khởi tạo đối tượng NhanVien mới trên Managed Heap thông qua toán tử 'new'.
        /// </summary>
        public NhanVien(string maNv, string hoTen, int namVaoLam, double luongCoBan, double diemHieuSuat = 8.50)
        {
            _maNv = maNv;
            _hoTen = hoTen;
            _namVaoLam = namVaoLam;
            _luongCoBan = luongCoBan;
            DiemHieuSuat = diemHieuSuat;
        }

        /// <summary>
        /// Cập nhật mức lương cơ bản của nhân viên (làm thay đổi dữ liệu bên trong object trên Heap).
        /// </summary>
        public void CapNhatLuongCoBan(double luongMoi)
        {
            _luongCoBan = luongMoi;
        }

        /// <summary>
        /// Hiển thị chi tiết hồ sơ nhân viên (dùng trong Chuyên đề 4: Class, Object & 'in' Reference).
        /// </summary>
        public void HienThiHoSo()
        {
            Console.WriteLine($"Ma NV: {_maNv} | Ho ten: {_hoTen} | Nam vao lam: {_namVaoLam} | Luong co ban: ${_luongCoBan}");
        }

        /// <summary>
        /// Hiển thị hồ sơ rút gọn kèm điểm hiệu suất (dùng trong Chuyên đề 6: Null & Reference Aliasing).
        /// </summary>
        public void HienThiTomTat()
        {
            Console.WriteLine($"Ma: {_maNv} | Ten: {_hoTen} | Nam: {_namVaoLam} | KPI: {DiemHieuSuat:F2}");
        }
    }
}
