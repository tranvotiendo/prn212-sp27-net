using TaxCalculator;

namespace PayrollTester
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=================================================================");
            Console.WriteLine(" LAB 01: CLASS LIBRARY & MODERN C# SYNTAX");
            Console.WriteLine("=================================================================\n");

            // 1. Invoke a void expression-bodied method from the external DLL library
            Console.WriteLine("[1. External DLL Notice]");
            Console.Write("   -> ");
            IncomeTaxHelper.PrintTaxPolicyNotice();

            Console.WriteLine();

            double grossPay = 2500.0;
            double flatTaxRate = 0.10;

            // 2. Use 'var' (Type Inference): compiler infers 'double' from the method's return type
            Console.WriteLine("[2. Formatting & 'var' Inference]");
            var netPay = IncomeTaxHelper.CalculateNetSalary(grossPay, flatTaxRate);

            // 2.1. Traditional string concatenation
            Console.WriteLine("   - [Concat]        Gross: $" + grossPay + " | Net Pay: $" + netPay);

            // 2.2. Composite formatting with placeholders
            Console.WriteLine("   - [Placeholder]   Gross: ${0} | Net Pay: ${1}", grossPay, netPay);

            // 2.3. String interpolation (recommended)
            Console.WriteLine($"   - [Interpolation] Gross: ${grossPay} | Net Pay: ${netPay}");

            // 2.4. Direct method invocation inside interpolation without an intermediate variable
            Console.WriteLine($"   - [Direct Call]   Executive Net Pay: ${IncomeTaxHelper.CalculateNetSalary(5000.0, 0.15)}");
        }
    }
}