namespace ActionGenericDelegate
{
    public delegate void AGenericDelegate(int n);
    internal class Program
    {
        static void Main(string[] args)
        {
            //ComputeExponent(2);
            //ReviewDelegate();
            IntroductionAGenericDelegte();
        }

        // Hàm cần >= 1 đầu vào cũng là action,
        // nhưng 2 đầu vào thì có thể là các cặp (int, string, double, ...)
        // Hàm nhiều tham số thì khác nhau về data type và thứ tự của nó
        // Nên Generic xuất hiện, Type T<>

        // Kết luận: Hàm void, có 1 hoặc nhiều đầu vào thì dùng Action<T>, ví dụ:
        // Action<int>          f = "Hàm có 1 đầu vào là int";
        // Action<char>         f = "Hàm có 1 đầu vào là char";
        // Action<int, int>     f = "Hàm có 2 đầu vào là int";
        // Action<Student, int> f = "Hàm có 2 đầu vào là Student và int";
        // Tối đa 16 đầu vào, tùy data type

        static void IntroductionAGenericDelegte()
        {
            Action<int> f1 = ComputeExponent;
            Console.WriteLine("Using ActionGenericDelegate");
            f1.Invoke(2);
        }
        static void ReviewDelegate()
        {
            AGenericDelegate f1 = ComputeExponent;
            AGenericDelegate f2 = delegate (int x)
            { Console.WriteLine($"{x}^2 = {Math.Pow(x, 2)}"); };
            f2.Invoke(2);

            AGenericDelegate f3 = x => Console.WriteLine($"{x}^2 = {Math.Pow(x, 2)}");
            f3.Invoke(3);
        }
        static void ComputeExponent(int x) =>
            Console.WriteLine($"{x}^2 = {Math.Pow(x, 2)}");
        static void ComputeExponentV2(int x)
        {
            double result = Math.Pow(x, 2);
            Console.WriteLine($"{x}^2 = {result}");
            Console.WriteLine($"{x}^2 = {Math.Pow(x, 2)}");
        }
    }
}
