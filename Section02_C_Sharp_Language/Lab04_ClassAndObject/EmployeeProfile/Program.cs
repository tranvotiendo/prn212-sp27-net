namespace EmployeeProfile
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=================================================================");
            Console.WriteLine(" LAB 04: CLASS, OBJECT ARCHITECTURE & 'IN' REFERENCE");
            Console.WriteLine("=================================================================\n");

            CreateEmployeeObject();
        }

        /// <summary>
        /// Instantiates an Employee object using the 'new' operator and demonstrates
        /// how the 'in' modifier behaves when applied to a reference-type parameter.
        /// </summary>
        static void CreateEmployeeObject()
        {
            // 1. Instantiate a new object in heap memory and bind it to reference variable 'emp'
            Console.WriteLine("[1. Heap Instantiation]");
            Employee emp = new Employee("EMP-001", "Tran Vo Tien Do", 2006, 1850.00);
            Console.Write("   -> ");
            emp.ShowProfile();

            Console.WriteLine();

            // 2. Challenge verification: Passing an object with the 'in' modifier
            Console.WriteLine("[2. 'in' Reference Modifier]");
            ProcessEmployeeWithInModifier(in emp);
            Console.Write("   -> ");
            emp.ShowProfile();
        }

        /// <summary>
        /// Demonstrates the 'in' parameter challenge with reference types:
        /// - Reassigning the reference variable itself ('targetEmp = new ...') is blocked at compile time.
        /// - Mutating internal state via methods ('targetEmp.UpdateBaseSalary(...)') remains permitted.
        /// </summary>
        static void ProcessEmployeeWithInModifier(in Employee targetEmp)
        {
            // Compile-time error: Cannot assign to variable 'targetEmp' because it is a readonly variable
            // targetEmp = new Employee("EMP-999", "Unauthorized", 2000, 0.0);

            // Valid: The reference itself is readonly, not the underlying heap object's state
            targetEmp.UpdateBaseSalary(2100.00);
            Console.WriteLine("   -> Updated employee base salary via 'in' reference successfully.");
        }
    }
}