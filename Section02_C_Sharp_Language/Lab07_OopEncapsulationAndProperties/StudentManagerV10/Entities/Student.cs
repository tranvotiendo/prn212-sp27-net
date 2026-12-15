using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagerV10.Entities
{
    public class Student
    {
        // Mẹo nếu quên cú pháp: gõ "propfull" rồi Tab Tab => IDE sinh sẵn backing field + property.
        // Việc của mình là sửa lại kiểu dữ liệu và tên cho đúng.
        //
        // Kỹ thuật này gọi là FULL PROPERTY:
        //   - backing field (_id): "nhà bếp", chống lưng, lưu value thật.
        //   - property (Id): "lễ tân", giao tiếp với bên ngoài.
        //
        // Nhược điểm: vẫn boiler plate (lặp công thức _field / Property cho từng thuộc tính).
        // Ưu điểm: có chỗ để KIỂM SOÁT giá trị đầu vào trong set (xem Yob bên dưới).
        private string _id = null!;
        public string Id
        {
            get => _id;
            set => _id = value;
        }

        private string _name = null!;
        public string Name
        {
            get => _name;
            set => _name = value;
        }

        private int _yob;
        public int Yob
        {
            get => _yob;
            set
            {
                // VALIDATE đầu vào: năm sinh nhỏ hơn 1950 thì coi là không hợp lệ -> gán 2000
                // (ví dụ minh hoạ: sinh viên mà sinh trước 1950 thì chắc nhập sai)
                if (value < 1950)
                    _yob = 2000;
                else
                    _yob = value;
            }
        }

        private double _gpa;
        public double Gpa
        {
            get => _gpa;
            set => _gpa = value;
        }

    }
}
