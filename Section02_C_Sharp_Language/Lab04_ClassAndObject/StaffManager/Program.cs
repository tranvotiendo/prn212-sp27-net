namespace StaffManager
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("  LAB 04  CLASS, OBJECT & IN REFERENCE");
            Console.WriteLine("  ────────────────────────────────────────────────────────────────");

            ManageEngineerProfile();
        }

        /// <summary>
        /// Instantiates an Engineer object using the 'new' operator and demonstrates
        /// how the 'in' modifier behaves when applied to a reference-type parameter.
        /// </summary>
        static void ManageEngineerProfile()
        {
            // 1. Instantiate a new object in heap memory and bind it to reference variable 'engineer'
            Console.WriteLine("  HEAP INSTANTIATION");
            Engineer engineer = new Engineer("ENG-001", "Tran Vo Tien Do", 2006, 1850.00);
            engineer.ShowProfile();

            Console.WriteLine();

            // 2. Challenge verification: Passing an object with the 'in' modifier
            Console.WriteLine("  'IN' REFERENCE MODIFIER");
            ProcessEngineerWithInModifier(in engineer);
            engineer.ShowProfile();
            Console.WriteLine("  ✓ Updated engineer base salary via 'in' reference");
        }

        /// <summary>
        /// Demonstrates the 'in' parameter challenge with reference types:
        /// - Reassigning the reference variable itself ('targetEngineer = new ...') is blocked at compile time.
        /// - Mutating internal state via methods ('targetEngineer.UpdateBaseSalary(...)') remains permitted.
        /// </summary>
        static void ProcessEngineerWithInModifier(in Engineer targetEngineer)
        {
            // Compile-time error: Cannot assign to variable 'targetEngineer' because it is a readonly variable
            // targetEngineer = new Engineer("ENG-999", "Unauthorized", 2000, 0.0);

            // Valid: The reference itself is readonly, not the underlying heap object's state
            targetEngineer.UpdateBaseSalary(2100.00);
        }
    }
}
