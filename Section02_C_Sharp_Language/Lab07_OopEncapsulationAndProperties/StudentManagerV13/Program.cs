using StudentManagerV13.Entities;

namespace StudentManagerV13
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // OBJECT INITIALIZER: kỹ thuật new qua con đường property.
            // TUYỆT ĐỐI không nhầm với named argument (dấu ":") chỉ dùng trong constructor/hàm.
            Student s = new()
            {
                Id = "SE1",
                Name = "An",
                Yob = 2006,
                Gpa = 9.0
            };
            Console.WriteLine(s);
        }
    }
}
