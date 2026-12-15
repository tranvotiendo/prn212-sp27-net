using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagerV08.Entities
{
    public class Student
    {
        // Backing field (field "chống lưng"/nhà bếp): vẫn PRIVATE để đảm bảo đóng gói.
        private string _id = null!;
        private string _name = null!;
        private int _yob;
        private double _gpa;

        // PROPERTY = "lễ tân / tiếp tân / bồi bàn": giao tiếp với bên ngoài (interface/mặt tiền).
        // Nhìn như biến (viết hoa PascalCase, public) nhưng có thêm thân hàm get/set => cú pháp "lai căng".
        //   - Bên ngoài s.Id          => tự gọi get
        //   - Bên ngoài s.Id = "SE1"  => tự gọi set, và "SE1" được đưa vào keyword value
        // Lúc run time, trình biên dịch tự convert về hàm get_Id() / set_Id(value) truyền thống.
        public string Id
        {
            get { return _id; }       // get: Return backing field
            set { _id = value; }      // set: gán value vào backing field
        }

        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        // Property mô tả "đặc tính/đặc điểm" của object (property = đặc điểm) => đọc rất tự nhiên:
        // student.Name, student.Yob giống nhìn căn cước công dân chứ không phải student.GetName().
        public int Yob
        {
            get { return _yob; }
            set { _yob = value; }
        }

        public double Gpa
        {
            get { return _gpa; }
            set { _gpa = value; }
        }

        // Dùng property bên trong class cũng được (gọi get).
        public override string ToString() => $"ID: {Id} | Name: {Name} | Yob: {Yob} | Gpa: {Gpa}";


    }
}
