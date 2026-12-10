namespace HrCoreLib
{
    /// <summary>
    /// Lớp tiện ích (Class Library - .dll) chứa các quy tắc tính lương và thuế thu nhập cho hệ thống EnterpriseHR.
    /// Minh họa: tách biệt nghiệp vụ (Business Logic) khỏi giao diện Console để tái sử dụng qua Project Reference.
    /// </summary>
    public class HrPolicyHelper
    {
        /// <summary>
        /// In thông báo chính sách thuế thu nhập cá nhân áp dụng cho nhân sự chính thức.
        /// Minh họa: Expression-Bodied Method (=>) cho hàm void 1 dòng.
        /// </summary>
        public static void InChinhSachLuong() =>
            Console.WriteLine("  Chinh sach     Ap dung muc thue TNCN co dinh 10% cho nhan su chinh thuc");

        /// <summary>
        /// Tính lương thực lãnh sau khi khấu trừ thuế thu nhập.
        /// Minh họa: XML Docs (///), tham số mặc định (tyLeThue = 0.10) và Expression-Bodied Method (=>).
        /// </summary>
        /// <param name="luongGross">Tổng thu nhập hàng tháng trước thuế (USD).</param>
        /// <param name="tyLeThue">Tỷ lệ thuế áp dụng dạng số thập phân (ví dụ: 0.10 là 10%).</param>
        /// <returns>Số tiền lương thực lãnh (Net) sau khi trừ thuế.</returns>
        public static double TinhLuongThucLanh(double luongGross, double tyLeThue = 0.10) =>
            luongGross * (1 - tyLeThue);
    }
}
