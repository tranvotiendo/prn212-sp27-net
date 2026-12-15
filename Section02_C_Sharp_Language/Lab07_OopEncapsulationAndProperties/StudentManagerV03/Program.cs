using StudentManagerV03.Entities;

namespace StudentManagerV03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Version 3 - Empty Contructor
            // Vẫn new được bình thường nhờ Empty Constructor tự sinh ngầm!
            // Tạo ra 1 object trống (tờ form trắng), toàn bộ field bên trong mang giá trị default
            Student s1 = new Student();
        }
    }
}
