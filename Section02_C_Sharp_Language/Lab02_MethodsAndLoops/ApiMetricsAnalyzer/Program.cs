namespace ApiMetricsAnalyzer
{
    internal class Program
    {
        // =========================================================================
        // TEST INPUT CONFIGURATION (Only adjust these inputs to test new cases)
        // =========================================================================
        private const int MaxBatchCount = 20;
        private const int TotalWorkerNodes = 20;
        private const int SequentialBatchLimit = 100;
        private const int MaxRetryAttempts = 10;

        // =========================================================================
        // AUTO-CALCULATED EXPECTED VALUES (Derived via closed-form math formulas)
        // =========================================================================
        // Formula for sum of 1..N: N * (N + 1) / 2
        private const int ExpectedSequentialPayload = SequentialBatchLimit * (SequentialBatchLimit + 1) / 2;

        // Formula for sum of even numbers in 1..M: let k = M / 2, sum = k * (k + 1)
        private const int EvenRetryCount = MaxRetryAttempts / 2;
        private const int ExpectedEvenRetryPenalty = EvenRetryCount * (EvenRetryCount + 1);
        // =========================================================================

        static void Main(string[] args)
        {
            Console.WriteLine("=================================================================");
            Console.WriteLine(" LAB 02: METHODS, LOOP ACCUMULATORS & EXPECTED VALUE VERIFICATION");
            Console.WriteLine("=================================================================\n");

            // Display active test configuration and auto-calculated expected values
            PrintTestConfiguration();

            Console.WriteLine();

            // 1. Print all batch IDs from 1 to MaxBatchCount
            PrintBatchSequence(MaxBatchCount);

            Console.WriteLine();

            // 2. Print only even-numbered worker nodes from 1 to TotalWorkerNodes
            PrintEvenWorkerNodes(TotalWorkerNodes);

            Console.WriteLine();

            // 3. Calculate and validate total payload units across sequential batches
            CalculateTotalSequentialPayload(SequentialBatchLimit, ExpectedSequentialPayload);

            Console.WriteLine();

            // 4. Return and validate sum of latency penalties for even-indexed retries
            int actualPenalty = SumEvenRetryPenalties(MaxRetryAttempts);

            Console.WriteLine($"[4. Unit Check] Expected: {ExpectedEvenRetryPenalty}ms | Actual: {actualPenalty}ms | Passed: {ExpectedEvenRetryPenalty == actualPenalty}");
        }

        // Helper: Displays all active test inputs and auto-calculated expected benchmarks
        static void PrintTestConfiguration()
        {
            Console.WriteLine("[Config] Active Test Configuration:");
            Console.WriteLine($"   - MaxBatchCount        : {MaxBatchCount}");
            Console.WriteLine($"   - TotalWorkerNodes     : {TotalWorkerNodes}");
            Console.WriteLine($"   - SequentialBatchLimit : {SequentialBatchLimit}");
            Console.WriteLine($"   - MaxRetryAttempts     : {MaxRetryAttempts}");
        }

        // 1. Sequential batch ID output
        // - Domain meaning: Displays sequential IDs of data batches processed from 1 to maxBatch.
        // - Technical concept: Void method using a basic 'for' loop and Console.Write() for inline horizontal formatting,
        //   followed by an empty Console.WriteLine() to cleanly break the line after the loop ends.
        static void PrintBatchSequence(int maxBatch)
        {
            Console.Write($"[1. Batch Sequence] Batch IDs (1..{maxBatch}): ");
            for (int i = 1; i <= maxBatch; i++)
            {
                Console.Write($"{i} ");
            }
            // Move cursor to a new line after horizontal output completes
            Console.WriteLine();
        }

        // 2. Even-numbered worker node filtering
        // - Domain meaning: Filters worker nodes with even IDs across a cluster (e.g., for load balancing or rolling maintenance).
        // - Technical concept: Combines a 'for' loop with a modulo condition (i % 2 == 0) to filter items dynamically
        //   rather than hardcoding step increments (i += 2).
        static void PrintEvenWorkerNodes(int totalNodes)
        {
            Console.Write($"[2. Even Nodes]     Worker Nodes (1..{totalNodes}): ");
            for (int i = 1; i <= totalNodes; i++)
            {
                if (i % 2 == 0)
                {
                    Console.Write($"{i} ");
                }
            }
            Console.WriteLine();
        }

        // 3. Sequential payload accumulation and validation
        // - Domain meaning: Computes cumulative payload units across sequential batches (increasing by 1 unit per batch).
        // - Technical concept: Demonstrates the accumulator pattern (actualTotal += i) and basic Unit Testing mindset
        //   by comparing Expected Value against Actual Value to catch off-by-one bugs.
        static void CalculateTotalSequentialPayload(int batchCount, int expectedTotal)
        {
            int actualTotal = 0;

            for (int i = 1; i <= batchCount; i++)
            {
                actualTotal += i;
            }

            Console.WriteLine($"[3. Payload Sum]    Total Sequential Payload (1..{batchCount}): {actualTotal} units (Matches Expected: {actualTotal == expectedTotal})");
        }

        // 4. Value-returning method for even-indexed retry penalties
        // - Domain meaning: Calculates total latency penalty (in ms) incurred on even-numbered retry attempts.
        // - Technical concept: Decouples calculation from console output by returning a single integer value,
        //   allowing the caller to reuse the result in expressions or automated assertions.
        static int SumEvenRetryPenalties(int maxRetries)
        {
            int totalPenalty = 0;

            for (int i = 1; i <= maxRetries; i++)
            {
                if (i % 2 == 0)
                {
                    totalPenalty += i;
                }
            }

            return totalPenalty;
        }
    }
}