using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagerV09.Entities
{
    public class Student
    {
        private string _id = null!;
        private string _name = null!;
        private int _yob;
        private double _gpa;

        // get/set chỉ có 1 câu lệnh => rút gọn bằng expression body (=>)
        // get => _id;           tương đương  get { return _id; }
        // set => _id = value;   tương đương  set { _id = value; }
        // Có thể trộn: cái này viết ex body, cái kia viết thân hàm, thậm chí trong 1 property.
        // Ctrl + K, D để format lại code.
        public string Id
        {
            get => _id;
            set => _id = value;
        }

        public string Name
        {
            get => _name;
            set => _name = value;
        }

        public int Yob
        {
            get => _yob;
            set => _yob = value;
        }

        // Ví dụ: get viết kiểu ex body, set viết kiểu thân hàm
        public double Gpa
        {
            get => _gpa;
            set { _gpa = value; }
        }
    }
}
