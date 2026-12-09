namespace TaxCalculator
{
    /// <summary>
    /// Provides utility methods for calculating personal income tax and net salary.
    /// </summary>
    public class IncomeTaxHelper
    {
        /// <summary>
        /// Prints a brief overview of standard tax calculation rules.
        /// </summary>
        public static void PrintTaxPolicyNotice() =>
            Console.WriteLine("Notice: Standard flat tax rate applies to taxable net income.");

        /// <summary>
        /// Calculates the net take-home pay after deducting income tax.
        /// </summary>
        /// <param name="grossSalary">Total monthly gross salary in USD.</param>
        /// <param name="taxRate">Applicable tax rate as a decimal (e.g., 0.10 for 10%).</param>
        /// <returns>The final net salary after tax deduction.</returns>
        public static double CalculateNetSalary(double grossSalary, double taxRate) =>
            grossSalary * (1 - taxRate);
    }
}