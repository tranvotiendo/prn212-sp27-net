using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagerV03.Entities
{
    public class Student
    {
        private string _id;
        private string _name;
        private int _yob;
        private double _gpa;

        // KHÔNG VIẾT BẤT KỲ CONSTRUCTOR NÀO Ở ĐÂY!
        // C# (và Java) sẽ tự động sinh ngầm cho class một Empty/Default Constructor:
        // public Student() { }

        // (Bổ sung thêm Get/Set, ToString(), ShowProfile())


        public string GetName() => _name;
        public void SetName(string name) => _name = name;
        public void SetYob(int yob) => _yob = yob;
        public void SetGpa(double gpa) => _gpa = gpa;

        public override string ToString() =>
            $"ID: {_id} | Name: {_name} | YOB: {_yob} | GPA: {_gpa}";

        public void ShowProfile() => Console.WriteLine(ToString());
    }
}
