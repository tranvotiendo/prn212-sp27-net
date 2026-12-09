namespace StaffManager
{
    /// <summary>
    /// Represents a NexusCloud operations engineer record.
    /// Demonstrates standard C# class anatomy: private _camelCase fields, constructor, and methods.
    /// </summary>
    public class Engineer
    {
        // Instance variables (Fields) follow Microsoft C# '_camelCase' naming convention
        private string _engineerId;
        private string _fullName;
        private int _joinYear;
        private double _baseSalary;

        /// <summary>
        /// Initializes a new instance of the <see cref="Engineer"/> class.
        /// Note: Prefixing fields with '_' eliminates ambiguity with local parameters without needing 'this.'.
        /// </summary>
        public Engineer(string engineerId, string fullName, int joinYear, double baseSalary)
        {
            _engineerId = engineerId;
            _fullName = fullName;
            _joinYear = joinYear;
            _baseSalary = baseSalary;
        }

        /// <summary>
        /// Updates the engineer's base salary.
        /// </summary>
        public void UpdateBaseSalary(double newSalary)
        {
            _baseSalary = newSalary;
        }

        /// <summary>
        /// Displays the engineer's profile details to the console.
        /// </summary>
        public void ShowProfile()
        {
            Console.WriteLine($"  {"ID",-18} {_engineerId}");
            Console.WriteLine($"  {"Name",-18} {_fullName}");
            Console.WriteLine($"  {"Join year",-18} {_joinYear}");
            Console.WriteLine($"  {"Base salary",-18} ${_baseSalary:N2}");
        }
    }
}
