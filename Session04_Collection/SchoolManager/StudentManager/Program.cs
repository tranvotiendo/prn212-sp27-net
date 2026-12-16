using StudentManager.Entities;

namespace StudentManager
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ReferenceTypeArray();
            ValueArrayInitializer();
            ValueTypeArray();
        }

        // Mảng chứa kiểu tham chiếu
        // Mỗi Student là một đối tượng được khởi tạo từ lớp Student.
        // bằng cách dùng toán tử new, gọi constructor có tham số hoặc
        // truyền value cho các property
        // Sử dụng Object Initializer để khởi tạo đối tượng và gán giá trị.
        static void ReferenceTypeArray()
        {
            // Ví dụ về biến kiểu giá trị: một giá trị đơn kiểu int.
            int yob = 2003;

            // Khởi tạo một đối tượng Student.
            // Mỗi Object có 1 biến để tham chiếu đến vùng chứa Object
            Student s1 = new Student();
            // Trong đó: Student là tên gọi, object | s1 là biến | new Student(...) là value
            // Phân biệt tên biến với giá trị hoặc đối tượng mà biến tham chiếu đến.

            // Khi có nhiều sinh viên, có thể cần nhiều biến và nhiều lần khởi tạo đối tượng.
            // Tạo mảng là thao tác riêng, khác với việc tạo từng đối tượng Student.
            // Cần phân biệt rõ từng lệnh new đang tạo mảng hay tạo đối tượng.
            // Có thể tạo mảng sinh viên trước, sau đó khởi tạo từng sinh viên sau.

            // Tạo mảng có 30 vị trí; chú ý sử dụng dấu ngoặc vuông [] để khai báo mảng.
            Student[] students = new Student[30];

            // Có thể hình dung các biến Student riêng lẻ như s1, s2, s3, s4, s5, s6, ...
            // Các vị trí tương ứng trong mảng là students[0], students[1], students[2], ...
            // Để lưu thông tin từng sinh viên, hãy gán một đối tượng Student vào phần tử mảng.
            students[0] = new Student();
            students[1] = new Student()
            {
                Id = "SE1001",
                Name = "Nguyen Minh Anh",
                Email = "minh.anh@example.com",
                Yob = 2002,
                Gpa = 8.2
            };

            // Có thể khởi tạo một đối tượng Student bằng Object Initializer.
            Student sampleStudent = new Student { Id = "SE1006" };

            students[2] = new Student()
            {
                Id = "SE1002",
                Name = "Tran Gia Bao",
                Email = "gia.bao@example.com",
                Yob = 2003,
                Gpa = 7.6
            };

            students[3] = new Student()
            {
                Id = "SE1003",
                Name = "Le Thu Ha",
                Email = "thu.ha@example.com",
                Yob = 2002,
                Gpa = 9.1
            };

            students[4] = new Student()
            {
                Id = "SE1004",
                Name = "Pham Quoc Huy",
                Email = "quoc.huy@example.com",
                Yob = 2004,
                Gpa = 6.8
            };

            Console.WriteLine("Student list:");
            // Có thể dùng for hoặc foreach.
            // Với foreach, kiểu của biến lặp cần tương ứng với kiểu phần tử trong mảng
            // Dùng int cho mảng int và Student cho mảng Student.
            Console.WriteLine("Traversal array using for-loop");
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine(students[i]);
            }
            Console.WriteLine("Traversal array using for-each");
            foreach (Student x in students)
            {
                if (x is not null)
                {
                    Console.WriteLine(x);
                }
            }
            Console.WriteLine();

            // Vòng lặp foreach duyệt lần lượt toàn bộ mảng.
            // Vòng lặp for cho phép chủ động lựa chọn phạm vi và vị trí kết thúc khi duyệt mảng.
            // Với mảng chưa được điền đầy đủ, for nên duyệt đến vùng hiện đang có giá trị (khác null), không duyệt hết cả mảng trừ khi mảng đã được điền đầy đủ.
            // Thông thường, dùng biến count để theo dõi số phần tử trong mảng đã được gán giá trị.
        }

        static void ValueArrayInitializer()
        {
            // Đây là cách khai báo mảng thứ hai. Kết quả và cách xử lý tương tự; điểm khác biệt là giá trị được gán ngay khi khai báo.
            int[] arr = { 5, 10, 15, 20, 25, 30, 35, 40, 45, 50 };

            // Có thể hình dung arr[0], arr[1], arr[2], ... tương tự các biến riêng lẻ như a, b, c, ...
            // Giá trị được gán ngay trong lúc khai báo mảng.
            // Mỗi phần tử tại chỉ số i nhận một giá trị tương ứng.

            // Mỗi cách khai báo mảng đều có ưu điểm và nhược điểm riêng.
            // Trước tiên, hãy in các phần tử của mảng.
            Console.WriteLine("Traversal array using for-loop");
            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write(arr[i] + " "); // tự động gọi ToString()
            }

            Console.WriteLine("\n\nTraversal array using for-each");
            foreach (int x in arr) // hoặc có thể dùng var thay cho int
            {
                Console.Write($"{x} ");
            }

            Console.WriteLine("\n");

            Console.WriteLine("Traversal array using for-each and \"var\"");
            foreach (var x in arr)
            {
                Console.Write($"{x} ");
            }
            Console.WriteLine("\n");
        }

        // Trong Java, cung cấp kiểu dữ liệu nguyên thủy và kiểu dữ liệu đối tượng/tham chiếu
        // Đây là các cách biểu diễn dữ liệu và quản lý dữ liệu trong bộ nhớ.
        // 1. Kiểu dữ liệu nguyên thủy (primitive data type): ví dụ int, long, float, double, char, boolean.
        // 2. Kiểu dữ liệu đối tượng/tham chiếu (object/reference data type): ví dụ String, File, Exception, Random, Math, Dog, Cat, Person, Student.
        //    Có thể hình dung biến lưu tham chiếu đến đối tượng được tạo ra.

        // C# có một số điểm tương đồng với Java về cách phân loại kiểu dữ liệu, nhưng hai ngôn ngữ không hoàn toàn giống nhau.
        // 1. Kiểu giá trị (value type): ví dụ int, long, float, double, char, bool.
        // 2. Kiểu tham chiếu (reference type): ví dụ string, mảng và các đối tượng như File, Exception, Random, Math, Dog, Cat, Person, Student.
        //    Biến kiểu tham chiếu lưu thông tin tham chiếu đến đối tượng.
        static void ValueTypeArray()
        {
            // Xét các biến kiểu giá trị như int, long, float, ...
            // Yêu cầu: lưu 10 số nguyên theo dãy 5, 10, 15, ... rồi tính tổng của chúng.
            // Bước 1: khai báo từng biến riêng lẻ theo cách thông thường.
            int a1 = 5, a2 = 10, a3 = 15, a4 = 20, a5 = 25, b = 30, c = 35, d = 40, e = 45, f = 50;

            // Tính tổng các giá trị.
            int sum = a1 + a2 + a3 + a4 + a5 + b + c + d + e + f;
            // Khi số lượng giá trị lớn, việc khai báo và xử lý từng biến riêng lẻ trở nên khó quản lý.

            // Bước 2: sử dụng mảng.
            int[] arr = new int[100];
            // Mảng cho phép khai báo nhiều phần tử cùng kiểu dữ liệu dưới một tên chung.
            // Các phần tử được truy cập bằng chỉ số; chỉ số bắt đầu từ 0.

            int[] numbers = new int[100];
            // Ví dụ: numbers[0], numbers[1], numbers[2], numbers[3], numbers[4], numbers[5], ...
            // Các phần tử này có thể được xem như những vị trí tương ứng với các biến a1, a2, a3, a4, a5, b, ...
            numbers[0] = 5;
            numbers[1] = 10;
            numbers[2] = 15;
            numbers[3] = 20;
            numbers[4] = 25;
            numbers[5] = 30;
            // Các phần tử tại chỉ số 6, 7, 8 và 9 chưa được gán giá trị tường minh.
            // In kết quả để quan sát các giá trị trong mảng.
            Console.WriteLine("Value of array");
            Console.WriteLine(numbers[0] + " " + numbers[1] + " " + numbers[2] + " " + numbers[3] + " " + numbers[4] + " " + numbers[5] + " " + numbers[6] + " " + numbers[7] + " " + numbers[8] + " " + numbers[9]);
            Console.WriteLine();
            // Cách in từng phần tử thủ công không hiệu quả hơn đáng kể so với xử lý từng biến riêng lẻ.

            // Sử dụng vòng lặp for để duyệt mảng.
            Console.WriteLine("Traversal array using for-loop");
            for (int i = 0; i < numbers.Length; i++)
            {
                if (numbers[i] != 0)
                {
                    Console.Write($"{numbers[i]} ");
                }    
            }

            // Tìm hiểu thêm các cấu trúc dữ liệu tập hợp như ArrayList, List, Map và Set.
        }
    }
}
