using CloudBilling;

namespace BillingApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("  LAB 01  CLASS LIBRARY & MODERN C# SYNTAX");
            Console.WriteLine("  ────────────────────────────────────────────────────────────────");

            // 1. Invoke a void expression-bodied method from the external DLL library
            Console.WriteLine("  EXTERNAL DLL NOTICE");
            ServerBillingHelper.PrintBillingPolicyNotice();

            Console.WriteLine();

            double baseFee = 2500.0;
            double enterpriseDiscountRate = 0.10;

            // 2. Use 'var' (Type Inference): compiler infers 'double' from the method's return type
            Console.WriteLine("  FORMATTING & 'VAR' INFERENCE");
            var netFee = ServerBillingHelper.CalculateNetMonthlyFee(baseFee, enterpriseDiscountRate);

            // 2.1. Traditional string concatenation
            Console.WriteLine("  Concat         Base: $" + baseFee + "   Net fee: $" + netFee);

            // 2.2. Composite formatting with placeholders
            Console.WriteLine("  Placeholder    Base: ${0}   Net fee: ${1}", baseFee, netFee);

            // 2.3. String interpolation (recommended)
            Console.WriteLine($"  Interpolation  Base: ${baseFee}   Net fee: ${netFee}");

            // 2.4. Direct method invocation inside interpolation without an intermediate variable
            Console.WriteLine($"  Direct         Base: ${baseFee}   Net fee: ${ServerBillingHelper.CalculateNetMonthlyFee(5000.0, 0.15)}");
        }
    }
}
