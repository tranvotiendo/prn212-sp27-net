using System;

namespace DelegateIntroduction
{
    // Trong một solution có thể có nhiều project.
    // Mỗi project có thể tổ chức mã nguồn thành nhiều namespace.
    // Mỗi namespace có thể chứa nhiều class và các kiểu dữ liệu khác.

    // Delegate là một kiểu dữ liệu dùng để tham chiếu đến các phương thức có cùng chữ ký.
    // Delegate có thể được xem như một kiểu dữ liệu riêng, bên cạnh các kiểu như Object (Student, Pet, ...).
    // Delegate được khai báo bên trong hoặc bên ngoài class; ví dụ này khai báo delegate ở cấp namespace.

    public delegate void MessageHandler();

    public class Notification
    {
        public Notification()
        {
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            DemonstrateSingleDelegateAssignment();
            DemonstrateDelegateReplacement();
            DemonstrateMulticastDelegate();
        }

        // Khai báo biến và sử dụng biến thường được thực hiện bên trong một phương thức hoặc một phạm vi phù hợp.
        // MessageHandler là một kiểu dữ liệu, có thể dùng để khai báo biến tương tự như các kiểu dữ liệu khác.

        // Ví dụ minh họa: một biến kiểu MessageHandler tham chiếu đến một phương thức phù hợp.
        // Biến delegate có thể được xem như một tên gọi khác hoặc một đại diện cho phương thức được gán.
        // Ví dụ về các biến thông thường: int value = 10; hoặc int yearOfBirth = 2003.

        static void DemonstrateSingleDelegateAssignment()
        {
            // Khởi tạo delegate bằng cú pháp tường minh với từ khóa new.
            MessageHandler firstHandler = new MessageHandler(LogApplicationStarted);

            // Có thể bỏ new và gán trực tiếp tên phương thức có cùng chữ ký.
            MessageHandler secondHandler = DisplaySystemStatus;

            // firstHandler và secondHandler đại diện cho các phương thức đã được gán.
            // Không thêm dấu ngoặc đơn sau tên phương thức khi chỉ muốn gán phương thức vào delegate.
            // Viết LogApplicationStarted() sẽ thực thi phương thức ngay, thay vì gán phương thức đó.

            // Cách gọi thứ nhất: gọi delegate như gọi một phương thức.
            firstHandler();
            secondHandler();

            // Cách gọi thứ hai: gọi delegate thông qua phương thức Invoke().
            Console.WriteLine("Calling delegates with the Invoke() method:");
            firstHandler.Invoke();
            secondHandler.Invoke();

            // Gọi firstHandler() tương đương với gọi firstHandler.Invoke().
            // Cả hai cách đều thực thi phương thức mà delegate đang tham chiếu đến.
        }

        static void DemonstrateDelegateReplacement()
        {
            MessageHandler messageHandler = LogApplicationStarted;

            // Dùng toán tử = để thay thế phương thức mà delegate đang tham chiếu.
            // Sau phép gán này, messageHandler không còn tham chiếu đến LogApplicationStarted.
            messageHandler = DisplaySystemStatus;

            // Tại một thời điểm, biến delegate này đang tham chiếu đến một phương thức.
            // Gọi delegate sẽ thực thi DisplaySystemStatus.
            messageHandler();

            // Cần phân biệt toán tử = với +=: = thay thế phương thức được tham chiếu,
            // còn += bổ sung thêm phương thức vào danh sách gọi của delegate.
        }

        static void DemonstrateMulticastDelegate()
        {
            // Delegate có thể lưu danh sách nhiều phương thức có cùng chữ ký.
            // Có thể hình dung delegate như một thành phần đại diện cho nhiều phương thức.
            // Delegate vẫn là một biến, nhưng có thể quản lý danh sách các phương thức được thêm vào.
            // Theo cách hình dung này, delegate giống một hộp chứa các tên phương thức cần gọi,
            // thay vì chỉ chứa một thông tin đơn lẻ như đối tượng Person, Cat hoặc Dog.

            MessageHandler messageHandler = new MessageHandler(LogApplicationStarted);
            messageHandler += DisplaySystemStatus;
            messageHandler += NotifyBackupCompleted;

            // Delegate lúc này đại diện cho ba phương thức; đây là multicast delegate.
            // Có thể gọi từng phương thức trực tiếp, gọi qua delegate bằng (), hoặc gọi qua Invoke().
            // Khi gọi qua delegate, các phương thức trong danh sách gọi được thực thi lần lượt.

            messageHandler();

            Console.WriteLine("Calling the multicast delegate with Invoke():");
            messageHandler.Invoke();
        }

        static void DemonstrateDelegateAdditionAndInvocation()
        {
            // Có thể tạo delegate từ phương thức đầu tiên rồi bổ sung các phương thức khác bằng +=.
            MessageHandler messageHandler = LogApplicationStarted;
            messageHandler += DisplaySystemStatus;
            messageHandler += NotifyBackupCompleted;

            // Cách gọi delegate thứ nhất: dùng toán tử gọi () sau biến delegate.
            messageHandler();

            // Cách gọi delegate thứ hai: dùng phương thức Invoke().
            messageHandler.Invoke();

            // Cũng có thể gọi từng phương thức trực tiếp, nhưng gọi qua delegate
            // giúp thực thi toàn bộ các phương thức đã được đăng ký.
        }

        static void LogApplicationStarted()
        {
            Console.WriteLine("Application started successfully.");
        }

        static void DisplaySystemStatus()
        {
            Console.WriteLine("System status: All services are operational.");
        }

        static void NotifyBackupCompleted()
        {
            Console.WriteLine("Backup completed successfully.");
        }

        // Trong tương lai, có thể bổ sung thêm nhiều phương thức phù hợp.
        // Các phương thức đó có thể nằm trong project hoặc thư viện DLL khác
        // tùy phạm vi truy cập và cách tổ chức chương trình.
        static void PrintHelloWorld()
        {
            Console.WriteLine("Hello, Delegate!");
        }

        // Các kiểu số như int, long, float và double dùng để biểu diễn các giá trị số.
    }
}
