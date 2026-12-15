using StudentManagerV09.Entities;

namespace StudentManagerV09
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // ----- Cách 1: new default rồi set từng property (kiểu chấm) -----
            Student s1 = new Student();
            s1.Id = "SE1";      // set
            s1.Name = "An";     // set
            s1.Yob = 2004;      // set
            s1.Gpa = 8.6;       // set
            Console.WriteLine(s1.Id + " - " + s1.Name);   // get
            Console.WriteLine("S1 detail: " + s1);        // "gọi thầm tên em" => ToString()

            // ----- Cách 2: OBJECT INITIALIZER – vừa new vừa set property trên 1 câu -----
            // Không có trong Java. ChatGPT hay dùng cách này.
            // - Thứ tự property tuỳ ý (ID trước hay Gpa trước đều được).
            // - Dùng dấu "=" (set property), KHÁC named argument của constructor dùng dấu ":".
            // - Vẫn gọi constructor rỗng, nên không cần tự viết constructor có tham số.
            Student s2 = new Student()
            {
                Id = "SE2",
                Gpa = 8.7,
                Name = "Binh",
                Yob = 2005
            };
            Console.WriteLine("S2 detail: " + s2);

            // Có thể bỏ cặp () khi dùng object initializer
            Student s3 = new Student
            {
                Id = "SE3",
                Name = "Cuong",
                Yob = 2006,
                Gpa = 7.5
            };
            Console.WriteLine("S3 detail: " + s3);
        }
    }
}
