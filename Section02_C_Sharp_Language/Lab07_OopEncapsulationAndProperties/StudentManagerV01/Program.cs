using StudentManagerV01.Entities;

namespace StudentManagerV01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Cách 1: Khai báo đầy đủ truyền thống
            Student s1 = new Student("SE123456", "Nguyen Van A", 2004, 8.6);
            Console.WriteLine("S1 show profile (traditional method):");
            s1.ShowProfile();

            // Cách 2: Gọi hàm ToString() trực tiếp và gọi ngầm
            Student s2 = new Student("SE200123", "Tran Van B", 2005, 8.7);
            Console.WriteLine("S2 show profile (ToString):");
            Console.WriteLine(s2.ToString());
            Console.WriteLine(s2); // Tự động đi gọi ToString()
            Console.WriteLine();

            // Cách 3: Target-typed new (C# 9+ - Bỏ tên class ở vế phải vì vế trái đã rõ kiểu)
            Student s3 = new("SE302571", "Nguyen Quoc C", 2006, 8.8);
            Console.WriteLine("S3 show profile (Target-type):");
            s3.ShowProfile();

            // Cách 4: Dùng từ khóa var (Type Inference - Suy luận kiểu từ vế phải)
            var s4 = new Student("SE401573", "Pham Van D", 2004, 8.9);
            Console.WriteLine("S4 show profile (Type Inference):");
            s4.ShowProfile();

            // Cách 5: Named Arguments (Chỉ rõ tên tham số để đảo thứ tự truyền đầu vào tùy thích)
            var s5 = new Student(name: "Nguyen Thi E", yob: 2007, gpa: 9.0, id: "SE576847");
            Console.WriteLine("S5 show profile (Named Arguments):");
            s5.ShowProfile();

            // Cách 6: Reference Aliasing - Hai biến object cùng trỏ 1 vùng new trên Heap
            Student s6 = s5;
            Console.WriteLine("S6 show profile (same address with S5):");
            s6.ShowProfile();

            // Thí nghiệm chứng minh truyền Object vào hàm là truyền tham chiếu ngầm:
            // Nếu sửa qua s6 (hoặc truyền s5/s6 vào hàm rồi gọi SetGpa), s5 cũng bị đổi theo!
            s6.SetGpa(9.9);
            Console.WriteLine("S5 after S6 updates GPA to 9.9:");
            s5.ShowProfile();
        }
    }
}
