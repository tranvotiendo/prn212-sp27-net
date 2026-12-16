using StudentManagerV2.Entities;
using System;

namespace StudentManagerV2.Services
{
    internal class Cabinet
    {
        // Có thể hình dung Cabinet như một chiếc tủ dùng để lưu trữ hồ sơ.
        // Đặc điểm chính của Cabinet là có một mảng làm không gian chứa các hồ sơ.
        // Cabinet cung cấp các thao tác CRUD: Create, Retrieve/Read, Update và Delete.
        // Trong cơ sở dữ liệu, các thao tác này có thể tương ứng với những truy vấn như SELECT, SUM hoặc JOIN.

        // Mở tủ và thêm một hồ sơ mới tương ứng với thao tác Add/Create.
        // Tìm một hồ sơ, chỉnh sửa thông tin rồi lưu lại tương ứng với thao tác Update.
        // Xóa một hồ sơ khỏi tủ tương ứng với thao tác Delete/Remove.
        // Tìm và lấy một hồ sơ cụ thể tương ứng với thao tác Search/Read/Retrieve One.
        // Sắp xếp hồ sơ theo tiêu chí như ngày tháng hoặc tên tương ứng với thao tác Sort.

        // Tủ cần có không gian để lưu trữ hồ sơ.
        private Student[] _list = new Student[300];

        // Ban đầu, tủ chưa chứa hồ sơ nào nên số lượng hiện tại bằng 0.
        private int _count = 0;

        // Khi thêm hồ sơ, _count tăng dần; hồ sơ mới được lưu tại vị trí tương ứng với chỉ số _count.

        // Vì sao sử dụng trường _list thay vì công khai một thuộc tính mảng?
        // public Student[] Students { get; set; }
        // Nếu thuộc tính là một mảng, thao tác set sẽ thay thế toàn bộ mảng, tức là phải gán cả một mảng hồ sơ.
        // Cách đó không phù hợp với tình huống cần thêm từng hồ sơ theo thời gian.
        // Với thuộc tính đơn như năm sinh (Yob), thao tác set thường cập nhật một giá trị đơn lẻ.
        // Thuộc tính mảng cần nhận một mảng; thuộc tính đơn lẻ nhận một giá trị đơn lẻ.
        // Vì vậy, Cabinet quản lý một mảng nội bộ và cung cấp thao tác thêm từng hồ sơ.
        // Phương thức Add giúp thêm hồ sơ lần lượt vào các vị trí còn trống.

        // Tư duy thiết kế theo SOLID (trong đó có các nguyên lý liên quan đến OOP).
        // S: Single Responsibility Principle — mỗi lớp nên tập trung vào một trách nhiệm chính.
        // Việc lưu hồ sơ vào đúng vị trí trong tủ là trách nhiệm phù hợp của lớp Cabinet.

        // Nhập thông tin hồ sơ trước khi lưu là trách nhiệm của thành phần khác.
        // Ứng dụng có thể nhận dữ liệu từ nhiều giao diện khác nhau như web, console, mobile hoặc desktop.
        // Cabinet không cần biết dữ liệu được nhập từ giao diện nào; nó chỉ cần nhận thông tin và lưu trữ.
        // Tách biệt phần nhập dữ liệu giúp ứng dụng hỗ trợ nhiều loại giao diện người dùng.
        // Đưa logic nhập liệu vào Cabinet sẽ làm lớp này khó bảo trì, mở rộng và tái sử dụng.
        // Vì vậy, xử lý nhập liệu nên được đặt riêng; đây là cách áp dụng nguyên lý Single Responsibility.

        public void AddNewStudent(string id, string name, string email, int yob, double gpa)
        {
            // Lưu hồ sơ vào vị trí tiếp theo còn trống trong mảng.
            _list[_count] = new Student()
            {
                Id = id,
                Name = name,
                Email = email,
                Yob = yob,
                Gpa = gpa
            };

            _count++;

            // Có thể bổ sung kiểm tra để tránh thêm hồ sơ khi tủ đã đầy.
        }

        // In danh sách sinh viên hiện có trong tủ.
        public void PrintStudentList()
        {
            Console.WriteLine($"Number of student: {_count}");
            for (int i = 0; i < _count; i++)
            {
                // Console.WriteLine gọi ToString() của đối tượng Student để tạo nội dung hiển thị.
                Console.WriteLine(_list[i]);
            }
        }
    }
}
