using StudentManagerV2.Services;

namespace StudentManagerV2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Mỗi Cabinet có mảng lưu trữ riêng với sức chứa 300 hồ sơ; ban đầu _count bằng 0.
            Cabinet softwareEngineeringCabinet = new Cabinet();
            Cabinet businessCabinet = new Cabinet();

            // Thêm hồ sơ bằng cách truyền đối số theo đúng thứ tự tham số của phương thức.
            softwareEngineeringCabinet.AddNewStudent(
                "SE1001",
                "Nguyen Minh Anh",
                "minh.anh@example.com",
                2002,
                8.6);

            // Named arguments cho phép ghi rõ tên tham số tương ứng với từng giá trị.
            softwareEngineeringCabinet.AddNewStudent(
                id: "SE1002",
                name: "Tran Gia Bao",
                email: "gia.bao@example.com",
                yob: 2003,
                gpa: 8.8);

            businessCabinet.AddNewStudent(
                "BU2001",
                "Le Quoc Cuong",
                "quoc.cuong@example.com",
                2003,
                6.6);

            // Có thể sử dụng named arguments để lời gọi phương thức dễ đọc hơn.
            businessCabinet.AddNewStudent(
                id: "BU2002",
                name: "Pham Thanh Dung",
                email: "thanh.dung@example.com",
                yob: 2004,
                gpa: 7.7);

            Console.WriteLine("List of students Software Engineering:");
            softwareEngineeringCabinet.PrintStudentList();

            Console.WriteLine("\nList of students Business:");
            businessCabinet.PrintStudentList();
        }
    }
}
