using StudentManagerV12.Entities;

namespace StudentManagerV12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // new + object initializer
            Student s1 = new Student
            {
                Id = "SE1",
                Name = "An",
                Yob = 2004,
                Gpa = 8.6
            };
            Console.WriteLine(s1);
        }
    }
}
