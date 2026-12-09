namespace ClusterRegistry
{
    internal class Program
    {
        private const int ModernGenHardwareYearThreshold = 2022;

        static void Main(string[] args)
        {
            Console.WriteLine("  LAB 06  REFERENCE MEMORY & NULL OPERATORS");
            Console.WriteLine("  ────────────────────────────────────────────────────────────────");

            PlayWithNullV1_UnassignedAndNullReference();
            PlayWithNullV2_SafeNullCheckAndConditionalOperator();
            PlayWithNullV3_SharedHeapReferenceAndDetachment();
            PlayWithNullV4_NullCoalescingFallbackWhenNull();
            PlayWithNullV5_NullCoalescingWhenAssigned();
            PlayWithNullV6_TernaryOperatorComparison();
        }

        /// <summary>
        /// Version 1: Demonstrates uninitialized local variables (compile-time error)
        /// vs. null-assigned references (runtime NullReferenceException).
        /// </summary>
        private static void PlayWithNullV1_UnassignedAndNullReference()
        {
            Console.WriteLine("  UNASSIGNED VS NULL REFERENCE");

            // 1. Unassigned local variable holds garbage memory; C# blocks usage at compile time.
            ServerNode unassignedNode;
            // unassignedNode.ShowNodeInfo();
            // Compile Error CS0165: Use of unassigned local variable

            // 2. Assigning null points the Stack reference to memory address 0x00 (bottom of RAM).
            ServerNode? nullNode = null;
            Console.WriteLine($"  {"nullNode is null",-18} {nullNode is null}");

            // Calling a method on a null reference compiles cleanly but crashes at runtime:
            // nullNode.ShowNodeInfo();
            // Runtime Error: System.NullReferenceException
            Console.WriteLine();
        }

        /// <summary>
        /// Version 2: Prevents NullReferenceException using traditional 'is null' checks
        /// and C#'s concise Null-Conditional Operator (?.).
        /// </summary>
        private static void PlayWithNullV2_SafeNullCheckAndConditionalOperator()
        {
            Console.WriteLine("  SAFE NULL GUARDS & CONDITIONAL (?.)");

            ServerNode? pendingNode = null;

            // Approach 1: Explicit null check with 'is null' / 'is not null'
            if (pendingNode is null)
            {
                Console.WriteLine($"  {"Guard check",-18} pendingNode points to null (instantiate first)");
            }
            else
            {
                pendingNode.ShowNodeInfo();
            }

            // Approach 2: Null-Conditional Operator (?.) — invokes ShowNodeInfo() only if non-null
            pendingNode?.ShowNodeInfo(); // Safely does nothing without throwing an exception
            Console.WriteLine($"  {"Null-conditional",-18} pendingNode?.ShowNodeInfo() skipped safely");
            Console.WriteLine();
        }

        /// <summary>
        /// Version 3: Contrasts Value Type independence against Reference Type aliasing
        /// ("two references pointing to the same Heap object") and null detachment.
        /// </summary>
        private static void PlayWithNullV3_SharedHeapReferenceAndDetachment()
        {
            Console.WriteLine("  VALUE TYPE VS SHARED HEAP ALIASING");

            // Part A: Value Types occupy independent Stack slots
            int allocatedVcpusA = 18;
            int allocatedVcpusB = allocatedVcpusA;
            allocatedVcpusB = 24;
            Console.WriteLine($"  {"Value type",-18} vCPUs A: {allocatedVcpusA}, vCPUs B: {allocatedVcpusB} (Independent)");

            // Part B: Reference Types share the same Heap memory address
            ServerNode primaryOpsView = new ServerNode("NODE-01", "HCMC-Edge-01", 2023, 98.60);
            ServerNode auditMirrorView = primaryOpsView; // Both point to the exact same Heap object

            primaryOpsView.ShowNodeInfo("Before mutation");

            // Mutating via auditMirrorView directly updates the shared Heap object
            auditMirrorView.UptimeScore = 99.50;
            primaryOpsView.ShowNodeInfo("After alias edit");

            // Detaching one reference to null does NOT destroy the Heap object or affect the other reference
            primaryOpsView = null!;
            primaryOpsView?.ShowNodeInfo(); // Skipped safely
            Console.WriteLine($"  {"After detach",-18} primaryOpsView?.ShowNodeInfo() skipped safely");
            auditMirrorView.ShowNodeInfo("Audit view"); // Still points to the valid Heap object
            Console.WriteLine();
        }

        /// <summary>
        /// Version 4: Uses the Null-Coalescing Operator (??) to supply a default fallback object
        /// when the source reference is null.
        /// </summary>
        private static void PlayWithNullV4_NullCoalescingFallbackWhenNull()
        {
            Console.WriteLine("  NULL-COALESCING (??) WHEN NULL");

            ServerNode? fetchedFromRegistry = null;

            // Equivalent to: fetchedFromRegistry is not null ? fetchedFromRegistry : new ServerNode(...)
            ServerNode activeNode = fetchedFromRegistry
                ?? new ServerNode("NODE-02", "SG-Backup-01", 2023, 99.20);

            activeNode.ShowNodeInfo("Fallback applied");
            Console.WriteLine();
        }

        /// <summary>
        /// Version 5: Verifies that the Null-Coalescing Operator (??) preserves the original object
        /// and ignores the right-hand fallback when the source reference is non-null.
        /// </summary>
        private static void PlayWithNullV5_NullCoalescingWhenAssigned()
        {
            Console.WriteLine("  NULL-COALESCING (??) WHEN ASSIGNED");

            ServerNode? fetchedFromRegistry = new ServerNode("NODE-09", "JP-Core-01", 2024, 99.90);

            ServerNode activeNode = fetchedFromRegistry
                ?? new ServerNode("NODE-03", "Fallback-Node", 2022, 97.50);

            activeNode.ShowNodeInfo("Original kept");
            Console.WriteLine();
        }

        /// <summary>
        /// Version 6: Demonstrates the Ternary Conditional Operator (? :) on both Value Types
        /// and Reference Types compared to (??).
        /// </summary>
        private static void PlayWithNullV6_TernaryOperatorComparison()
        {
            Console.WriteLine("  TERNARY CONDITIONAL (? :)");

            // 1. Ternary operator with Value Type condition
            int nodeProvisionYear = 2024;
            string hardwareTier = nodeProvisionYear >= ModernGenHardwareYearThreshold
                ? "Modern Gen-4 Hardware (Eligible)"
                : "Legacy Hardware";
            Console.WriteLine($"  {"Value condition",-18} Year {nodeProvisionYear} → {hardwareTier}");

            // 2. Ternary operator replicating null fallback behavior
            ServerNode? candidateNode = null;
            ServerNode verifiedNode = candidateNode is not null
                ? candidateNode
                : new ServerNode("NODE-04", "US-West-02", 2023, 98.85);

            verifiedNode.ShowNodeInfo("Reference fallback");
        }
    }
}
