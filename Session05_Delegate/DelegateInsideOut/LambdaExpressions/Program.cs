namespace LambdaExpressions
{
    // Delegate này đại diện cho các phương thức nhận một số nguyên và không trả về giá trị.
    // Phương thức được gán cần có chữ ký tương thích với void Method(int value).
    public delegate void NumberAction(int value);

    internal class Program
    {
        static void Main(string[] args)
        {
            DemonstrateLambdaProgression();
        }

        static void DemonstrateLambdaProgression()
        {
            // Cách 1: sử dụng phương thức có tên (explicit method).
            // Phương thức được khai báo riêng và có thể được tái sử dụng ở nhiều nơi.
            NumberAction numberAction = PrintNumberThreeTimes;
            numberAction(3);

            // Cách 2: sử dụng anonymous method/function.
            // Phần thân phương thức được viết trực tiếp tại nơi gán cho delegate,
            // không cần khai báo một phương thức có tên riêng.
            numberAction = delegate (int value)
            {
                Console.WriteLine($"{value}{value}{value}{value}");
            };

            // Dấu chấm phẩy kết thúc toàn bộ câu lệnh gán delegate.
            numberAction(9);

            // Cách 3: sử dụng lambda expression để rút gọn cú pháp của anonymous function.
            // Lambda gồm danh sách tham số, toán tử => và phần thân biểu thức hoặc khối lệnh.
            // Khi phần thân là một biểu thức, có thể viết gọn trên một dòng.

            // Có thể ghi rõ kiểu dữ liệu của tham số.
            numberAction = (int value) => Console.WriteLine($"{value} {value} {value} {value} {value}");
            numberAction(10);

            // Nếu kiểu tham số có thể được suy ra từ chữ ký của delegate,
            // có thể bỏ kiểu và giữ lại dấu ngoặc đơn quanh tham số.
            numberAction = (value) => Console.WriteLine($"{value} {value} {value} {value} {value}");
            numberAction(68);

            // Với lambda chỉ có một tham số, có thể bỏ cả kiểu dữ liệu và dấu ngoặc đơn.
            numberAction = value => Console.WriteLine($"{value}-{value}-{value}-{value}-{value}-{value}");
            numberAction(6789);

            // Có thể dùng lambda để định nghĩa trực tiếp thao tác tính lũy thừa bậc ba,
            // thay vì khai báo một phương thức riêng hoặc viết anonymous method dạng đầy đủ.
            numberAction = number => Console.WriteLine($"{number}^3 = {Math.Pow(number, 3)}");
            numberAction(56);
        }

        // Phương thức có tên: nhận một số và in số đó ba lần liên tiếp.
        static void PrintNumberThreeTimes(int number) => Console.WriteLine($"{number}{number}{number}");
        // Đây là expression-bodied method: phương thức có tên, dùng toán tử => và có một biểu thức làm thân.
        // Expression-bodied method là cú pháp rút gọn cho phương thức; không đồng nhất với lambda expression.
    }
}
