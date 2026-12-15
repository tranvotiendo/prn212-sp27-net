using StudentManagerV07.Entities;

namespace StudentManagerV07
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Version 7 - Boilerplate Code vs. Encapsulation
            PlayWithGetSet();
            PlayWithEncapsulation();
        }

        // ================== KHẢO SÁT GET / SET TRÊN BIẾN THƯỜNG ==================
        static void PlayWithGetSet()
        {
            int yob = 2000;   // biến cục bộ (local variable), khai báo trong hàm

            // KẾT LUẬN 1: TÊN BIẾN đứng một mình = GET (lấy value của biến ra dùng)
            Console.WriteLine("Get yob: " + yob);
            int age = 2024 - yob;           // lấy yob ra tính toán cũng là get
            Console.WriteLine("Age: " + age);

            // KẾT LUẬN 2: TÊN BIẾN = value  => SET (thay đổi value của biến)
            yob = 2004;
            Console.WriteLine("Get yob again (after setting): " + yob);

            // => Tên biến mang sẵn 2 ý nghĩa Get và Set, tùy cách dùng.
            // => Hàm Get/Set truyền thống thực chất cũng chỉ là: Return biến / biến = value.
        }

        // ================== KHÔNG ĐÓNG GÓI (field public) ==================
        static void PlayWithEncapsulation()
        {
            Student s1 = new Student();   // constructor default => field default

            // Chạm trực tiếp được, KHÔNG cần hàm Get/Set
            Console.WriteLine("Get ID: " + s1.Id);       // null/rỗng
            Console.WriteLine("Get Yob: " + s1.Yob);     // 0

            s1.Id = "SE1";     // set
            s1.Name = "An";    // set
            s1.Yob = 2004;     // set
            s1.Gpa = 8.6;      // set
            Console.WriteLine("After setting: " + s1.Id + " - " + s1.Name + " - " + s1.Yob + " - " + s1.Gpa);

            // ƯU: code ngắn gọn, không boiler plate.
            // NHƯỢC: public hết = lộ hết thông tin, ai cũng sửa được cả biến xử lý nội bộ
            //        => vi phạm ENCAPSULATION (tính đóng gói/che dấu dữ liệu).
            // Thử đổi field thành private => báo lỗi "inaccessible due to its protection level".
        }
    }
}
