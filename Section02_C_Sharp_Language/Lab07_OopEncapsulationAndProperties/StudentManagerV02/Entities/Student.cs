using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagerV02.Entities
{
    public class Student
    {
        private string _id;
        private string _name;
        private int _yob;
        private double _gpa;

        // Constructor đầy đủ 4 tham số
        public Student(string id, string name, int yob, double gpa)
        {
            _id = id;
            _name = name;
            _yob = yob;
            _gpa = gpa;
        }

        // Constructor rút gọn 2 tham số (các field còn lại nhận giá trị default)
        public Student(string id, string name, int yob)
        {
            _id = id;
            _name = name;
            _yob = yob;
        }

        public string GetName() => _name;
        public void SetName(string name) => _name = name;
        public void SetYob(int yob) => _yob = yob;
        public void SetGpa(double gpa) => _gpa = gpa;

        public override string ToString() =>
            $"ID: {_id} | Name: {_name} | YOB: {_yob} | GPA: {_gpa}";

        public void ShowProfile() => Console.WriteLine(ToString());
    }
}
