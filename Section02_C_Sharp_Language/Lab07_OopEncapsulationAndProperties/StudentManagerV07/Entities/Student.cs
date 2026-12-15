using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagerV07.Entities
{
    public class Student
    {
        // Để PUBLIC => ai cũng chạm trực tiếp được vào biến, không cần hàm Get/Set nữa.
        // Quy ước C#: thành viên public đặt tên PascalCase (chữ hoa đầu).
        // (Private thì mới dùng _camelCase.)
        // Cố tình để public hết các field (vi phạm tính đóng gói Encapsulation)
        public string Id;
        public string Name;
        public int Yob;
        public double Gpa;

        public Student()
        {

        }

    }
}
