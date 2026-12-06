namespace HelloWorld
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Comments are ignored by C# when the program runs

            // Display a welcome message
            Console.WriteLine("Welcome to the greeting program!");

            // Ask for the user's name
            Console.Write("What is your name? ");
            string name = Console.ReadLine() ?? "stranger";
            if (name == "")
            {
                name = "stranger";
            }

            // Display a personalized greeting
            Console.WriteLine($"Hello, {name}! It's great to meet you.");
            Console.WriteLine();

            // Converts to all uppercase
            string uppercaseName = name.ToUpper();
            Console.WriteLine($"UppercaseName: {uppercaseName}");
            // Converts to all lowercase
            string lowercaseName = name.ToLower();
            Console.WriteLine($"LowercaseName: {lowercaseName}");
            Console.WriteLine();

            //Test empty string
            Console.Write("Please enter to test empty string!");
            name = Console.ReadLine();

            Console.WriteLine($"Is null: {name == null}");
            Console.WriteLine($"Is empty string: {name == ""}");
            Console.WriteLine();

          

            //Test null string
            Console.WriteLine("Please Ctrl-C to test null!");
            name = Console.ReadLine();

            Console.WriteLine($"Is null: {name == null}");
            Console.WriteLine($"Is empty string: {name == ""}");
        }
    }
}
