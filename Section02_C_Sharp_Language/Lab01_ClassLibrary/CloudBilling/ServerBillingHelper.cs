namespace CloudBilling
{
    /// <summary>
    /// Provides utility methods for calculating NexusCloud server billing, discounts, and net monthly fees.
    /// </summary>
    public class ServerBillingHelper
    {
        /// <summary>
        /// Prints a brief overview of standard NexusCloud server billing rules.
        /// </summary>
        public static void PrintBillingPolicyNotice() =>
            Console.WriteLine("  Notice         Standard discount & billing policy applies to NexusCloud servers");

        /// <summary>
        /// Calculates the net monthly server fee after applying an enterprise discount rate.
        /// </summary>
        /// <param name="baseFee">Total monthly base server fee in USD.</param>
        /// <param name="discountRate">Applicable discount rate as a decimal (e.g., 0.10 for 10%).</param>
        /// <returns>The final net monthly fee after discount.</returns>
        public static double CalculateNetMonthlyFee(double baseFee, double discountRate) =>
            baseFee * (1 - discountRate);
    }
}
