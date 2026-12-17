
namespace AnonymousFunctions
{
    // Delegate này đại diện cho các phương thức nhận một số nguyên và không trả về giá trị.
    // Các phương thức được gán phải có chữ ký tương thích: void Method(int value).
    public delegate void NumberAction(int value);

    internal class Program
    {
        static void Main(string[] args)
        {
            DemonstrateAnonymousPowerFunction();
            PrintNumberFourTimes(1);
            PrintNumberThreeTimes(1);
            DemonstrateAnonymousFunction();
            DemonstrateNamedDelegateAndMulticast();
            DemonstrateDelegateReplacement();
        }

        // Các phương thức được gán cho delegate phải thuộc một class.
        // Phương thức static có thể được tham chiếu trực tiếp bằng tên class khi cần.
        // Phương thức instance cần một đối tượng được khởi tạo trước khi có thể được tham chiếu.

        // Nhận một số và in số đó ba lần liên tiếp.
        static void PrintNumberThreeTimes(int number)
        {
            Console.WriteLine($"{number}{number}{number}");
        }

        // Nhận một số và in ra bình phương của số đó.
        static void PrintSquare(int number)
        {
            // Cách 1: sử dụng nội suy chuỗi (string interpolation).
            Console.WriteLine($"The square of {number} is {number * number}.");

            // Cách 2: ghép chuỗi.
            Console.WriteLine("The square of " + number + " is " + (number * number) + ".");

            // Cách 3: sử dụng placeholder trong chuỗi định dạng.
            Console.WriteLine("The square of {0} is {1}.", number, number * number);
        }

        // Nhận một số nguyên và in số đó bốn lần liên tiếp.
        // Ví dụ: đầu vào 9 thì kết quả hiển thị là 9999.
        // Cách 1: khai báo một phương thức riêng có tên rõ ràng (explicit method).
        static void PrintNumberFourTimes(int number)
        {
            Console.WriteLine($"{number}{number}{number}{number}");
        }

        // Cách 2: sử dụng anonymous function.
        // Anonymous function không cần khai báo thành một phương thức có tên riêng.
        // Thân hàm được viết trực tiếp tại nơi gán cho biến delegate và phải tương thích
        // với chữ ký của delegate đã khai báo.
        static void DemonstrateAnonymousFunction()
        {
            NumberAction repeatFourTimes = delegate (int number)
            {
                Console.WriteLine($"{number}{number}{number}{number}");
            };

            // Anonymous function được gán cho biến delegate, sau đó được gọi thông qua biến đó.
            // Dù hàm không có tên riêng, delegate cung cấp một tên tham chiếu để gọi hàm.
            // Có thể xem đây là một hàm được định nghĩa ngay tại nơi cần sử dụng (inline/on the go).
            repeatFourTimes(9);
        }

        // Minh họa delegate có tham số, cách thay thế phương thức được tham chiếu và multicast delegate.
        static void DemonstrateNamedDelegateAndMulticast()
        {
            Console.WriteLine("Invoking methods that accept an integer and return no value:");

            NumberAction numberAction = PrintNumberThreeTimes;

            // Delegate nhận tham số giống phương thức gốc: mỗi lần gọi cần truyền một số nguyên.
            numberAction(5);
            numberAction.Invoke(3);

            // Dùng toán tử = để thay thế phương thức hiện được delegate tham chiếu.
            // Gán tên phương thức mà không có dấu ngoặc đơn chỉ thiết lập delegate, chưa thực thi phương thức.
            // Phương thức chỉ chạy khi delegate được gọi bằng () hoặc Invoke().
            Console.WriteLine("Printing the square of a number:");
            numberAction = PrintSquare;
            numberAction.Invoke(10);
            numberAction(5);

            // Dùng += để bổ sung phương thức vào danh sách gọi của delegate.
            // Khi gọi multicast delegate, các phương thức được thực thi theo thứ tự đã đăng ký.
            Console.WriteLine("Invoking a multicast delegate:");
            numberAction += PrintNumberThreeTimes;
            numberAction(6);
        }

        // Minh họa kết quả của phép gán =: phương thức mới thay thế phương thức được gán trước đó.
        static void DemonstrateDelegateReplacement()
        {
            NumberAction numberAction = PrintNumberThreeTimes;
            numberAction = PrintSquare;

            // Tương tự phép gán cho biến thông thường, phép gán mới thay thế giá trị/tham chiếu cũ.
            numberAction(4);
        }

        // Minh họa anonymous function dùng để tính lũy thừa bậc năm.
        // Có thể viết một phương thức có tên riêng hoặc khai báo anonymous function ngay tại nơi gán delegate.
        static void DemonstrateAnonymousPowerFunction()
        {
            NumberAction printFifthPower = delegate (int number)
            {
                Console.WriteLine($"{number}^5 = {Math.Pow(number, 5)}");
            };

            printFifthPower(10);
        }
    }
}
