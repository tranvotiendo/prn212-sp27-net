using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NullableEmployee
{
    /// <summary>
    /// Represents a corporate employee record.
    /// Demonstrates standard C# class anatomy: private _camelCase fields, constructor, and methods.
    /// </summary>
    public class Employee
    {
        // Instance variables (Fields) follow Microsoft C# '_camelCase' naming convention
        private string _employeeId;
        private string _fullName;
        private int _birthYear;
        private double _baseSalary;

        /// <summary>
        /// Initializes a new instance of the <see cref="Employee"/> class.
        /// Note: Prefixing fields with '_' eliminates ambiguity with local parameters without needing 'this.'.
        /// </summary>
        public Employee(string employeeId, string fullName, int birthYear, double baseSalary)
        {
            _employeeId = employeeId;
            _fullName = fullName;
            _birthYear = birthYear;
            _baseSalary = baseSalary;
        }

        /// <summary>
        /// Updates the employee's base salary.
        /// </summary>
        public void UpdateBaseSalary(double newSalary)
        {
            _baseSalary = newSalary;
        }

        /// <summary>
        /// Displays the employee's profile details to the console.
        /// </summary>
        public void ShowProfile()
        {
            Console.WriteLine($"[Employee] ID: {_employeeId} | Name: {_fullName} | Birth Year: {_birthYear} | Base Salary: ${_baseSalary:N2}");
        }
    }
}