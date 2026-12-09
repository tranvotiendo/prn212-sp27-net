using SystemNotifier.Templates;

namespace SystemNotifier
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=================================================================");
            Console.WriteLine(" LAB 05: STRING FORMATTING, VERBATIM & NAMESPACES");
            Console.WriteLine("=================================================================\n");

            // 1. Demonstrate 3 string formatting techniques
            PrintServerMetrics();

            Console.WriteLine(); // Add a blank line separator

            // 2. Demonstrate practical usage of verbatim strings (@) with file paths
            ConfigureLogPaths();

            Console.WriteLine();

            // 3. Invoke a static method from a class in a different namespace
            Console.WriteLine("[3. Cross-Namespace Call]");
            DeploymentAlert.PrintDeployBanner();
        }

        // 1. String formatting techniques: Concatenation, Placeholder, and Interpolation
        static void PrintServerMetrics()
        {
            Console.WriteLine("[1. String Formatting]");

            // Declare local variables using camelCase convention
            string serverName = "API-Gateway-01";
            int cpuUsage = 42;
            double memoryGb = 12.8;

            // Method 1: Traditional string concatenation using the '+' operator
            Console.WriteLine("   - [Concat]        Server: " + serverName + " | CPU: " + cpuUsage + "% | RAM: " + memoryGb + "GB");

            // Method 2: Composite formatting using indexed placeholders
            Console.WriteLine("   - [Placeholder]   Server: {0} | CPU: {1}% | RAM: {2}GB", serverName, cpuUsage, memoryGb);

            // Method 3: String interpolation (recommended in modern C# projects)
            Console.WriteLine($"   - [Interpolation] Server: {serverName} | CPU: {cpuUsage}% | RAM: {memoryGb}GB");
        }

        // 2. Practical usage of verbatim strings (@): Handling file paths and connection strings
        static void ConfigureLogPaths()
        {
            Console.WriteLine("[2. Verbatim & Interpolation]");

            // Without @: Must escape backslashes (\\) to prevent \n and \t from being parsed as escape sequences
            string rawPath = "D:\\SystemLogs\\NewLogs\\Temp\\error.log";
            Console.WriteLine($"   - [Escape Path]   : {rawPath}");

            // With @ (Verbatim): Treat backslashes as literal characters, allowing direct Windows path copy-pasting
            string cleanPath = @"D:\SystemLogs\NewLogs\Temp\error.log";
            Console.WriteLine($"   - [Verbatim Path] : {cleanPath}");

            // Combine verbatim (@) and interpolation ($@) for dynamic configuration strings
            string backupFolder = "2026_12";
            string dbConnection = $@"Server=localhost\SQLEXPRESS;Database=AppLogs_{backupFolder};Trusted_Connection=True;";
            Console.WriteLine($"   - [DB Config]     : {dbConnection}");
        }
    }
}