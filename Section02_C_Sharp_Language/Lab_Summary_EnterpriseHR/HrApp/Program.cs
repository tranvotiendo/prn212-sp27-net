using HrCoreLib;
using HrCoreLib.Templates;

namespace HrApp
{
    internal class Program
    {
        // =========================================================================
        // CẤU HÌNH DỮ LIỆU KIỂM THỬ (Chuyên đề 2 & 3 - Hằng số biên dịch 'const')
        // Từ khóa 'const' nhúng giá trị trực tiếp vào metadata lúc biên dịch (compile-time).
        // =========================================================================
        private const int TongSoCaLamViec = 20;
        private const int GioiHanNgayCong = 100;
        private const int SoCaThuongToiDa = 10;
        private const int NguongTangCaGio = 80;
        private const int QuyPhepNamBanDau = 12;
        private const int NamTuyenDungChuanMoi = 2022;

        // =========================================================================
        // GIÁ TRỊ KỲ VỌNG TỰ ĐỘNG (Tính bằng công thức toán học để tự kiểm chứng)
        // =========================================================================
        // Công thức tổng 1..N: N * (N + 1) / 2 (tránh lỗi sai biên vòng lặp < hay <=)
        private const int KyVongTongGioCong = GioiHanNgayCong * (GioiHanNgayCong + 1) / 2;

        // Công thức tổng các số chẵn trong 1..M: đặt k = M / 2, tổng = k * (k + 1)
        private const int SoCaChan = SoCaThuongToiDa / 2;
        private const int KyVongDiemThuongCaChan = SoCaChan * (SoCaChan + 1);
        // =========================================================================

        static void Main(string[] args)
        {
            Console.WriteLine("=== ENTERPRISE HR: TONG HOP KIEN THUC C# (LAB 01 -> LAB 06) ===\n");

            ChuyenDe01_ThuVienDllVaVar();
            ChuyenDe02_PhuongThucVongLapVaKiemThu();
            ChuyenDe03_CoCheTruyenThamSo();
            ChuyenDe04_ClassObjectVaInReference();
            ChuyenDe05_XuLyChuoiVerbatimVaNamespace();
            ChuyenDe06_BoNhoThamChieuVaToanTuNull();
        }

        // =========================================================================
        // CHUYÊN ĐỀ 01: CLASS LIBRARY (.dll), PROJECT REFERENCE, =>, XML DOCS & 'var'
        // =========================================================================
        static void ChuyenDe01_ThuVienDllVaVar()
        {
            Console.WriteLine("--- [CHUYEN DE 01] Class Library (.dll), '=>' & tu khoa 'var' ---");

            // 1. Gọi hàm static void viết bằng expression-bodied (=>) từ thư viện HrCoreLib.dll
            HrPolicyHelper.InChinhSachLuong();

            // 2. Từ khóa 'var' (Type Inference): trình biên dịch tự suy luận kiểu tĩnh 'double'
            //    từ kiểu trả về của hàm lúc compile (KHÔNG phải kiểu động 'dynamic').
            double luongGross = 2500.0;
            var luongNet = HrPolicyHelper.TinhLuongThucLanh(luongGross); // dùng tyLeThue mặc định = 0.10

            Console.WriteLine($"Nhan su: Gross = ${luongGross} | Net = ${luongNet}");
            Console.WriteLine($"Quan ly (thue 15%): Net = ${HrPolicyHelper.TinhLuongThucLanh(5000.0, 0.15)}");
            Console.WriteLine();
        }

        // =========================================================================
        // CHUYÊN ĐỀ 02: PHƯƠNG THỨC (void vs return), VÒNG LẶP & EXPECTED vs ACTUAL
        // =========================================================================
        static void ChuyenDe02_PhuongThucVongLapVaKiemThu()
        {
            Console.WriteLine("--- [CHUYEN DE 02] Phuong thuc, Vong lap tich luy & Kiem thu ---");

            // 1. Hàm void dùng vòng lặp 'for' + Console.Write() in trên cùng 1 dòng
            InDanhSachMaCa(TongSoCaLamViec);

            // 2. Kết hợp 'for' + điều kiện chia hết (i % 2 == 0) để lọc ca chẵn linh hoạt
            InCacCaLamChan(TongSoCaLamViec);

            // 3. Mẫu tích lũy (Accumulator: thucTe += i) & đối chiếu Expected vs Actual
            KiemTraTongGioCong(GioiHanNgayCong, KyVongTongGioCong);

            // 4. Hàm trả về giá trị (return int) tách biệt tính toán khỏi Console.WriteLine (Single Responsibility)
            int diemThucTe = TinhTongDiemCaChan(SoCaThuongToiDa);
            Console.WriteLine($"Diem ca chan: Actual = {diemThucTe} | Expected = {KyVongDiemThuongCaChan} | Pass = {KyVongDiemThuongCaChan == diemThucTe}");
            Console.WriteLine();
        }

        static void InDanhSachMaCa(int tongSoCa)
        {
            Console.Write($"Danh sach ca (1..{tongSoCa}): ");
            for (int i = 1; i <= tongSoCa; i++)
            {
                Console.Write($"{i} ");
            }
            Console.WriteLine(); // Xuống dòng sau khi in ngang xong
        }

        static void InCacCaLamChan(int tongSoCa)
        {
            Console.Write($"Ca lam chan (1..{tongSoCa}): ");
            for (int i = 1; i <= tongSoCa; i++)
            {
                if (i % 2 == 0)
                {
                    Console.Write($"{i} ");
                }
            }
            Console.WriteLine();
        }

        static void KiemTraTongGioCong(int soNgay, int kyVong)
        {
            int thucTe = 0;
            for (int i = 1; i <= soNgay; i++)
            {
                thucTe += i;
            }

            Console.WriteLine($"Tong gio cong (1..{soNgay}): {thucTe} gio (Khop Expected: {thucTe == kyVong})");
        }

        static int TinhTongDiemCaChan(int soCaToiDa)
        {
            int tongDiem = 0;
            for (int i = 1; i <= soCaToiDa; i++)
            {
                if (i % 2 == 0)
                {
                    tongDiem += i;
                }
            }
            return tongDiem;
        }

        // =========================================================================
        // CHUYÊN ĐỀ 03: TRUYỀN THAM SỐ (Value, in, out, ref) VỚI VALUE TYPE
        // =========================================================================
        static void ChuyenDe03_CoCheTruyenThamSo()
        {
            Console.WriteLine("--- [CHUYEN DE 03] Truyen tham so (Value, in, out, ref) ---");

            // 1. Pass by Value (Mặc định): CLR tạo bản sao độc lập trên Stack -> biến gốc không đổi
            int luongThuViec = 1000;
            Console.WriteLine($"[Value] Truoc khi goi ham: ${luongThuViec}");
            MoPhongThuongTamTinh_ByValue(luongThuViec);
            Console.WriteLine($"[Value] Sau khi goi ham:   ${luongThuViec} (Khong doi)");

            // 2. 'in' (Read-Only Reference): Truyền địa chỉ để tránh copy nhưng cấm sửa bên trong
            int mucTranLuong = 5000;
            KiemTraTranLuong_In(in mucTranLuong);

            // 3. 'out' (Output Reference): 1 vòng lặp trả về nhiều kết quả cùng lúc
            //    Cho phép khai báo inline 'out int ...' (C# 7.0+); hàm được gọi BẮT BUỘC phải gán giá trị cho mọi biến out
            QuetChamCongMotLuot_Out(
                GioiHanNgayCong,
                NguongTangCaGio,
                out int tongHoSo,
                out int hoSoCaChan,
                out int soCaTangCa,
                out int tongGioTichLuy
            );
            Console.WriteLine($"[Out] Ho so: {tongHoSo} | Ca chan: {hoSoCaChan} | Tang ca: {soCaTangCa} | Tong gio: {tongGioTichLuy}");

            // 4. 'ref' (Read-Write Reference): Tham chiếu 2 chiều, sửa trực tiếp ô nhớ của biến gốc
            //    Bắt buộc phải khởi tạo giá trị trước khi truyền vào hàm
            int quyPhepNam = QuyPhepNamBanDau;
            Console.WriteLine($"[Ref] Quy phep nam truoc khi tru: {quyPhepNam} ngay");
            TruNgayNghiPhep_Ref(ref quyPhepNam, soNgayNghi: 3);
            Console.WriteLine($"[Ref] Quy phep nam sau khi tru:   {quyPhepNam} ngay (Sua truc tiep)");
            Console.WriteLine();
        }

        static void MoPhongThuongTamTinh_ByValue(int luongBanSao)
        {
            luongBanSao += 200;
            Console.WriteLine($"   -> Ben trong ham (ban sao): ${luongBanSao}");
        }

        static void KiemTraTranLuong_In(in int mucTran)
        {
            // mucTran = 6000; // Lỗi biên dịch: Không thể gán lại biến 'in' vì nó là readonly
            Console.WriteLine($"[In] Muc tran luong chi doc: ${mucTran}");
        }

        static void QuetChamCongMotLuot_Out(
            int gioiHan,
            int nguongTangCa,
            out int tongHoSo,
            out int hoSoCaChan,
            out int soCaTangCa,
            out int tongGio)
        {
            // Bắt buộc khởi tạo tất cả biến 'out' trước khi thoát khỏi hàm
            tongHoSo = 0;
            hoSoCaChan = 0;
            soCaTangCa = 0;
            tongGio = 0;

            for (int id = 1; id <= gioiHan; id++)
            {
                tongHoSo++;
                tongGio += id;

                if (id % 2 == 0)
                {
                    hoSoCaChan++;
                }

                if (id >= nguongTangCa)
                {
                    soCaTangCa++;
                }
            }
        }

        static void TruNgayNghiPhep_Ref(ref int soNgayConLai, int soNgayNghi)
        {
            if (soNgayNghi > 0 && soNgayConLai >= soNgayNghi)
            {
                soNgayConLai -= soNgayNghi;
            }
        }

        // =========================================================================
        // CHUYÊN ĐỀ 04: CLASS, OBJECT (STACK/HEAP) & 'in' VỚI REFERENCE TYPE
        // =========================================================================
        static void ChuyenDe04_ClassObjectVaInReference()
        {
            Console.WriteLine("--- [CHUYEN DE 04] Class, Object (Heap) & 'in' voi Reference Type ---");

            // Biến 'nv' nằm trên Stack, giữ địa chỉ vùng nhớ của object NhanVien được cấp phát trên Managed Heap
            NhanVien nv = new NhanVien("HR-001", "Tran Vo Tien Do", 2024, 1850.00);
            nv.HienThiHoSo();

            // Truyền object bằng từ khóa 'in':
            // - CẤM gán lại biến tham chiếu (targetNv = new NhanVien(...) -> Lỗi biên dịch)
            // - CHO PHÉP gọi hàm thay đổi dữ liệu bên trong object trên Heap (targetNv.CapNhatLuongCoBan(...))
            DieuChinhLuongQuaIn(in nv);
            nv.HienThiHoSo();
            Console.WriteLine();
        }

        static void DieuChinhLuongQuaIn(in NhanVien targetNv)
        {
            // targetNv = new NhanVien("HR-999", "Khong hop le", 2020, 0); // Lỗi biên dịch CS8331
            targetNv.CapNhatLuongCoBan(2100.00);
            Console.WriteLine("   -> Da cap nhat luong co ban qua tham chieu 'in'.");
        }

        // =========================================================================
        // CHUYÊN ĐỀ 05: FORMAT CHUỖI (+, {0}, $""), VERBATIM (@, $@) & NAMESPACE
        // =========================================================================
        static void ChuyenDe05_XuLyChuoiVerbatimVaNamespace()
        {
            Console.WriteLine("--- [CHUYEN DE 05] Format chuoi, Verbatim (@ / $@) & Namespace ---");

            string maMayChu = "HR-Portal-01";
            int soNhanSu = 120;

            // 1. So sánh 3 kỹ thuật format chuỗi (chỉ làm 1 lần tại đây cho cả Solution)
            Console.WriteLine("[Concat]        Portal: " + maMayChu + " | Nhan su: " + soNhanSu);
            Console.WriteLine("[Placeholder]   Portal: {0} | Nhan su: {1}", maMayChu, soNhanSu);
            Console.WriteLine($"[Interpolation] Portal: {maMayChu} | Nhan su: {soNhanSu}");

            // 2. Verbatim string (@): giữ nguyên ký tự '\' trong đường dẫn Windows mà không cần escape '\\'
            string duongDanThuong = "D:\\EnterpriseHR\\Logs\\Payroll\\audit.log";
            string duongDanVerbatim = @"D:\EnterpriseHR\Logs\Payroll\audit.log";
            string kyLuong = "2026_12";
            string chuoiKetNoiDb = $@"Server=localhost\SQLEXPRESS;Database=EnterpriseHR_{kyLuong};Trusted_Connection=True;";

            Console.WriteLine($"[Escape Path]   {duongDanThuong}");
            Console.WriteLine($"[Verbatim Path] {duongDanVerbatim}");
            Console.WriteLine($"[DB Config]     {chuoiKetNoiDb}");

            // 3. Gọi static method từ một namespace khác (HrCoreLib.Templates)
            Console.WriteLine();
            ThongBaoNhanSu.InBannerTongKet();
            Console.WriteLine();
        }

        // =========================================================================
        // CHUYÊN ĐỀ 06: BỘ NHỚ THAM CHIẾU & TOÁN TỬ NULL (?. , ?? , ? : , null!)
        // =========================================================================
        static void ChuyenDe06_BoNhoThamChieuVaToanTuNull()
        {
            Console.WriteLine("--- [CHUYEN DE 06] Bo nho tham chieu & Toan tu Null ---");

            // 1. Biến chưa khởi tạo (CS0165) vs Biến gán null (trỏ về 0x00 - gây NullReferenceException nếu gọi hàm)
            NhanVien bienChuaGan;
            // bienChuaGan.HienThiTomTat(); // Lỗi biên dịch CS0165: Use of unassigned local variable

            NhanVien? hoSoRong = null;
            Console.WriteLine($"hoSoRong is null: {hoSoRong is null}");

            // 2. Null Guard (is null) & Null-Conditional Operator (?.)
            //    Nếu bên trái là null thì bỏ qua lời gọi hàm một cách an toàn, không văng exception
            if (hoSoRong is null)
            {
                Console.WriteLine("[Guard Check] hoSoRong dang la null.");
            }
            hoSoRong?.HienThiTomTat(); // Bỏ qua an toàn vì hoSoRong == null

            // 3. Value Type (độc lập trên Stack) vs Reference Type Aliasing (cùng trỏ 1 object trên Heap)
            int ngayPhepA = 12;
            int ngayPhepB = ngayPhepA;
            ngayPhepB = 15;
            Console.WriteLine($"[Value Type] PhepA = {ngayPhepA}, PhepB = {ngayPhepB} (Doc lap)");

            NhanVien gocHr = new NhanVien("HR-002", "Nguyen Minh An", 2023, 1900, 8.60);
            NhanVien banSaoKiemToan = gocHr; // Cả 2 biến cùng trỏ vào 1 object duy nhất trên Heap
            gocHr.HienThiTomTat();

            banSaoKiemToan.DiemHieuSuat = 9.50; // Sửa qua biến này -> biến kia cũng thấy thay đổi
            Console.WriteLine("[Alias] Sau khi sua DiemHieuSuat qua banSaoKiemToan:");
            gocHr.HienThiTomTat();

            // Tách 1 biến về null (null!) KHÔNG xóa object trên Heap và không ảnh hưởng biến còn lại
            gocHr = null!;
            gocHr?.HienThiTomTat(); // Bỏ qua an toàn
            Console.WriteLine("[Detachment] Sau khi gocHr = null, banSaoKiemToan van con du lieu:");
            banSaoKiemToan.HienThiTomTat();

            // 4. Null-Coalescing Operator (??): Trả về giá trị dự phòng nếu bên trái là null
            NhanVien? duLieuTuDb = null;
            NhanVien nvMacDinh = duLieuTuDb ?? new NhanVien("HR-003", "Tran Hoang Binh", 2023, 1700, 9.20);
            Console.WriteLine("[Fallback ??] Khi duLieuTuDb == null:");
            nvMacDinh.HienThiTomTat();

            //    Nếu bên trái KHÁC null -> Giữ nguyên object gốc, bỏ qua vế phải
            NhanVien? duLieuCoSan = new NhanVien("HR-009", "Le Quoc Cuong", 2024, 2400, 9.90);
            NhanVien nvGiuNguyen = duLieuCoSan ?? new NhanVien("HR-000", "Du phong", 2022, 1000, 7.00);
            Console.WriteLine("[Keep Original ??] Khi duLieuCoSan != null:");
            nvGiuNguyen.HienThiTomTat();

            // 5. Toán tử 3 ngôi (? :) trên Value Type và Reference Type
            int namVaoLam = 2024;
            string nhomNhanSu = namVaoLam >= NamTuyenDungChuanMoi ? "Nhan su the he moi" : "Nhan su ky cuu";
            Console.WriteLine($"[Ternary Value] Nam {namVaoLam} -> {nhomNhanSu}");

            NhanVien? ungVien = null;
            NhanVien nvChot = ungVien is not null ? ungVien : new NhanVien("HR-004", "Pham Gia Dung", 2023, 2000, 8.85);
            Console.WriteLine("[Ternary Ref] Ket qua sau khi kiem tra is not null:");
            nvChot.HienThiTomTat();
        }
    }
}
