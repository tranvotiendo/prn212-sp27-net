using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagerV01.Entities
{
    internal class Student
    {
        // Đặc điểm / Field / State của một object (quy tắc con lạc đà + dấu gạch dưới _)
        private string _id;
        private string _name;
        private int _yob;
        private double _gpa;

        public Student(string id, string name, int yob, double gpa)
        {
            _id = id;
            _name = name;
            _yob = yob;
            _gpa = gpa;
        }

        // Các hàm Getter (Hỏi thông tin lẻ - dùng Expression Body =>)
        public string GetName() => _name;
        public int SetYob() => _yob;
        public double GetGgpa() => _gpa;

        // Các hàm Setter (Chỉnh sửa thông tin - dùng Expression Body =>)
        public void SetName(string name) => _name = name;
        public void SetYob(int yob) => _yob = yob;
        public void SetGpa(double gpa) => _gpa = gpa;

        // Hàm Flex toàn bộ thông tin theo chiều dọc (ShowProfile)
        public void ShowProfile()
        {
            Console.WriteLine("My profile:______________________");
            Console.WriteLine("ID: " + _id);
            Console.WriteLine("Name: {0}", _name);
            Console.WriteLine($"Yob: {_yob}");
            Console.WriteLine(@$"Gpa: {_gpa}");
            Console.WriteLine();
        }

        // Hàm chuẩn hóa ToString() (Ghi đè từ lớp cha System.Object)
        public override string ToString() => $"ID: {_id} | Name: {_name} | Yob: {_yob} | GPA: {_gpa}";
    }
}
