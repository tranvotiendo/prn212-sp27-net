using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagerV12.Entities
{
    public class Student
    {
        // AUTO-IMPLEMENTED PROPERTY:
        // Bỏ luôn backing field và thân get/set. Hậu trường, runtime/compiler TỰ SINH:
        //   - backing field ẩn (kiểu <Id>k__BackingField)
        //   - get và set truyền thống
        // Mình không thấy "nhà bếp", chỉ thấy "lễ tân".
        // Mẹo gõ nhanh: "prop" rồi Tab Tab, sau đó sửa kiểu + tên (nhớ viết hoa chữ đầu).
        // Muốn chặn/kiểm tra value khi set thì phải quay lại full property (V10).
        // (Java không có sẵn; cộng đồng Java phải dùng thư viện Lombok, và Lombok không phải JDK chính chủ.)
        public string Id { get; set; } = null!;
        public string Name { get; set; } = null!;
        public int Yob { get; set; }
        public double Gpa { get; set; }

        public override string ToString() => $"ID: {Id} | Name: {Name} | Yob: {Yob} | Gpa: {Gpa}";
    }
}
