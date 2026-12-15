using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagerV05.Entities
{
    public class Student
    {
        private string _id;
        private string _name;
        private int _yob;
        private double _gpa;

        // LƯU Ý QUAN TRỌNG:
        // Một khi class ĐÃ CÓ bất kỳ constructor có tham số nào bên dưới,
        // C# Runtime sẽ TUYỆT ĐỐI KHÔNG tự sinh ngầm Empty Constructor nữa!
        // Muốn dùng new Student() rỗng thì BẮT BUỘC phải tự gõ thêm bằng tay
        // (dùng phím tắt: ctor + Tab + Tab)
        public Student()
        {
        }

        public Student(string id)
        {
            _id = id;
        }

        // Dùng từ khóa : this(id) để gọi lại constructor 1 tham số ở trên cho đỡ lặp code
        public Student(string id, string name) : this(id)
        {
            _name = name;
        }
    }
}
