using TaxCalculator;

namespace PayrollTester
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Invoke a void expression-bodied method from the external DLL library
            IncomeTaxHelper.PrintTaxPolicyNotice();

            Console.WriteLine();

            double grossPay = 2500.0;
            double flatTaxRate = 0.10;

            // Use 'var' (Type Inference): compiler infers 'double' from the method's return type
            var netPay = IncomeTaxHelper.CalculateNetSalary(grossPay, flatTaxRate);
          
            // 1. Traditional string concatenation
            Console.WriteLine("[Concat]        Gross: $" + grossPay + " | Net Pay: $" + netPay);

            // 2. Composite formatting with placeholders
            Console.WriteLine("[Placeholder]   Gross: ${0} | Net Pay: ${1}", grossPay, netPay);

            // 3. String interpolation (recommended)
            Console.WriteLine($"[Interpolation] Gross: ${grossPay} | Net Pay: ${netPay}");

            // Direct method invocation inside interpolation without an intermediate variable
            Console.WriteLine($"[Direct Call]   Executive Net Pay: ${IncomeTaxHelper.CalculateNetSalary(5000.0, 0.15)}");
        }
    }
}