using StudentManagerV02.Entities;

namespace StudentManagerV2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1. Khởi tạo đầy đủ & Named Arguments
            Student s1 = new Student("SE123456", "Nguyen Van A", 2004, 8.6);
            Student s2 = new(gpa: 8.7, yob: 2004, name: "Tran Van Binh", id: "SE234678");

            // 2. Khởi tạo 3 tham số -> _gpa mang giá trị default (0)
            var s3 = new Student("SE345567", "Nguyen Thi C", 2000);
            Console.WriteLine("Before Set: " + s3);

            // Gọi Set chỉ cập nhật field trên vùng nhớ hiện tại, không tạo vùng nhớ mới
            s3.SetYob(2005);
            s3.SetGpa(9.99);
            Console.WriteLine("After Set:  " + s3);

            // 3. Truyền biến object vào hàm -> cùng trỏ một vùng nhớ
            ModifyGpa(s1, 10.0);
            Console.WriteLine("After Edit: " + s1);

            // 4. Anonymous object: tạo và gọi một lần, không giữ biến tham chiếu lâu dài
            Console.Write("Anonymous:  ");
            new Student("SE402345", "Nguyen Van D", 2005, 9.0).ShowProfile();

            // 5. Ngắt tham chiếu bằng null
            s2 = null;
        }

        static void ModifyGpa(Student x, double gpa)
        {
            x.SetGpa(gpa);
        }
    }
}