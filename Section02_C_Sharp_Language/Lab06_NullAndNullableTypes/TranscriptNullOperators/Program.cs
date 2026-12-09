namespace TranscriptNullOperators
{
    internal class Program
    {
        private const int ScholarshipEligibilityYearThreshold = 2022;

        static void Main(string[] args)
        {
            Console.WriteLine("=== LAB 05 (PROJECT 1): REFERENCE MEMORY & NULL OPERATORS ===\n");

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
            Console.WriteLine("--- [V1] Unassigned Variable vs. Null Reference ---");

            // 1. Unassigned local variable holds garbage memory; C# blocks usage at compile time.
            StudentTranscript unassignedRecord;
            // unassignedRecord.ShowTranscript(); 
            // Compile Error CS0165: Use of unassigned local variable

            // 2. Assigning null points the Stack reference to memory address 0x00 (bottom of RAM).
            StudentTranscript? nullRecord = null;
            Console.WriteLine($"nullRecord is null: {nullRecord is null}");

            // Calling a method on a null reference compiles cleanly but crashes at runtime:
            // nullRecord.ShowTranscript(); 
            // Runtime Error: System.NullReferenceException
            Console.WriteLine();
        }

        /// <summary>
        /// Version 2: Prevents NullReferenceException using traditional 'is null' checks
        /// and C#'s concise Null-Conditional Operator (?.).
        /// </summary>
        private static void PlayWithNullV2_SafeNullCheckAndConditionalOperator()
        {
            Console.WriteLine("--- [V2] Safe Null Guards & Null-Conditional Operator (?.) ---");

            StudentTranscript? pendingRecord = null;

            // Approach 1: Explicit null check with 'is null' / 'is not null'
            if (pendingRecord is null)
            {
                Console.WriteLine("[Guard Check] pendingRecord points to null. Please instantiate an object first.");
            }
            else
            {
                pendingRecord.ShowTranscript();
            }

            // Approach 2: Null-Conditional Operator (?.) — invokes ShowTranscript() only if non-null
            Console.WriteLine("[Null-Conditional ?.] Executing pendingRecord?.ShowTranscript():");
            pendingRecord?.ShowTranscript(); // Safely does nothing without throwing an exception
            Console.WriteLine();
        }

        /// <summary>
        /// Version 3: Contrasts Value Type independence against Reference Type aliasing
        /// ("two references pointing to the same Heap object") and null detachment.
        /// </summary>
        private static void PlayWithNullV3_SharedHeapReferenceAndDetachment()
        {
            Console.WriteLine("--- [V3] Value Type vs. Shared Heap Reference Aliasing ---");

            // Part A: Value Types occupy independent Stack slots
            int semesterCreditsA = 18;
            int semesterCreditsB = semesterCreditsA;
            semesterCreditsB = 24;
            Console.WriteLine($"[Value Type] CreditsA: {semesterCreditsA}, CreditsB: {semesterCreditsB} (Independent)");

            // Part B: Reference Types share the same Heap memory address
            StudentTranscript primaryAdvisorView = new StudentTranscript("SE1801", "Nguyen Minh An", 2023, 8.60);
            StudentTranscript deanAuditView = primaryAdvisorView; // Both point to the exact same Heap object

            Console.WriteLine("[Reference Type] Before score adjustment:");
            primaryAdvisorView.ShowTranscript();

            // Mutating via deanAuditView directly updates the shared Heap object
            deanAuditView.CapstoneScore = 9.50;
            Console.WriteLine("[Reference Type] After deanAuditView updates CapstoneScore to 9.50:");
            primaryAdvisorView.ShowTranscript();

            // Detaching one reference to null does NOT destroy the Heap object or affect the other reference
            primaryAdvisorView = null!;
            Console.WriteLine("[Detachment] After primaryAdvisorView = null:");
            primaryAdvisorView?.ShowTranscript(); // Skipped safely
            deanAuditView.ShowTranscript();       // Still points to the valid Heap object
            Console.WriteLine();
        }

        /// <summary>
        /// Version 4: Uses the Null-Coalescing Operator (??) to supply a default fallback object
        /// when the source reference is null.
        /// </summary>
        private static void PlayWithNullV4_NullCoalescingFallbackWhenNull()
        {
            Console.WriteLine("--- [V4] Null-Coalescing Operator (??) When Source Is Null ---");

            StudentTranscript? fetchedFromDatabase = null;

            // Equivalent to: fetchedFromDatabase is not null ? fetchedFromDatabase : new StudentTranscript(...)
            StudentTranscript activeRecord = fetchedFromDatabase
                ?? new StudentTranscript("SE1802", "Tran Hoang Binh", 2023, 9.20);

            Console.WriteLine("[Fallback Applied] activeRecord resolved to default instance:");
            activeRecord.ShowTranscript();
            Console.WriteLine();
        }

        /// <summary>
        /// Version 5: Verifies that the Null-Coalescing Operator (??) preserves the original object
        /// and ignores the right-hand fallback when the source reference is non-null.
        /// </summary>
        private static void PlayWithNullV5_NullCoalescingWhenAssigned()
        {
            Console.WriteLine("--- [V5] Null-Coalescing Operator (??) When Source Is Non-Null ---");

            StudentTranscript? fetchedFromDatabase = new StudentTranscript("SE1809", "Le Quoc Cuong", 2024, 9.90);

            StudentTranscript activeRecord = fetchedFromDatabase
                ?? new StudentTranscript("SE1803", "Fallback Student", 2022, 7.50);

            Console.WriteLine("[Original Preserved] activeRecord kept fetchedFromDatabase:");
            activeRecord.ShowTranscript();
            Console.WriteLine();
        }

        /// <summary>
        /// Version 6: Demonstrates the Ternary Conditional Operator (? :) on both Value Types
        /// and Reference Types compared to (??).
        /// </summary>
        private static void PlayWithNullV6_TernaryOperatorComparison()
        {
            Console.WriteLine("--- [V6] Ternary Conditional Operator (? :) ---");

            // 1. Ternary operator with Value Type condition
            int studentEnrollmentYear = 2024;
            string cohortStatus = studentEnrollmentYear >= ScholarshipEligibilityYearThreshold
                ? "New Curriculum Cohort (Eligible)"
                : "Legacy Curriculum Cohort";
            Console.WriteLine($"[Value Condition] Year {studentEnrollmentYear} -> {cohortStatus}");

            // 2. Ternary operator replicating null fallback behavior
            StudentTranscript? candidateRecord = null;
            StudentTranscript verifiedRecord = candidateRecord is not null
                ? candidateRecord
                : new StudentTranscript("SE1804", "Pham Gia Dung", 2023, 8.85);

            Console.WriteLine("[Reference Condition] Resolved verifiedRecord via (? :):");
            verifiedRecord.ShowTranscript();
            Console.WriteLine();
        }
    }
}