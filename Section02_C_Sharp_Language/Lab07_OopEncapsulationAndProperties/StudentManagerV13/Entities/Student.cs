using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagerV13.Entities
{
    public class Student
    {
        // Bản tổng kết:
        //  - Dữ liệu được bảo vệ (đóng gói) nhờ property (không lộ field thô).
        //  - Không boiler plate nhờ auto-implemented property.
        //  - Dùng như biến (s.Name, s.Name = "...") nhưng thực chất là gọi Get/Set.
        //
        // Khi nào dùng cái nào?
        //  - Chỉ cần get/set thuần (vd class DTO map table database, API)  => auto property.
        //  - Cần kiểm tra/biến đổi giá trị đầu vào                          => full property (prop full).
        public string Id { get; set; } = null!;
        public string Name { get; set; } = null!;
        public int Yob { get; set; }
        public double Gpa { get; set; }

        public override string ToString() => $"ID: {Id} | Name: {Name} | Yob: {Yob} | Gpa: {Gpa}";
    }
}
