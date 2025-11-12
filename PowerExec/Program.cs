using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;

namespace PowerExec
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("=== PowerExec - Agent gRPC Launcher ===");
            Console.WriteLine();

            // Căută scriptul în mai multe locații
            string[] possiblePaths = {
                Path.Combine(Directory.GetCurrentDirectory(), "RunAll.ps1"),
                Path.Combine(AppContext.BaseDirectory, "RunAll.ps1"),
                Path.Combine(Directory.GetParent(Directory.GetCurrentDirectory())?.Parent?.Parent?.FullName ?? "", "RunAll.ps1"),
                "D:\\Projects-PAD\\Agent Grpc\\PowerExec\\RunAll.ps1"
            };

            string scriptPath = null;
            foreach (string path in possiblePaths)
            {
                if (File.Exists(path))
                {
                    scriptPath = path;
                    break;
                }
            }

            if (scriptPath == null)
            {
                Console.WriteLine("Error: RunAll.ps1 not found in any of the expected locations:");
                foreach (string path in possiblePaths)
                {
                    Console.WriteLine($"  - {path}");
                }
                Console.WriteLine();
                Console.WriteLine("Please make sure RunAll.ps1 is in the same directory as this executable.");
                Console.ReadLine();
                return;
            }

            Console.WriteLine($"Found script: {scriptPath}");
            Console.WriteLine();

            // Afișează opțiunile
            Console.WriteLine("Select protocol:");
            Console.WriteLine("1. HTTP");
            Console.WriteLine("2. HTTPS (Recommended)");
            Console.WriteLine("3. HTTP + HTTPS");
            Console.WriteLine();

            Console.Write("Enter your choice (1-3, default 2): ");
            string choice = Console.ReadLine();

            string protocolChoice = string.IsNullOrEmpty(choice) ? "2" : choice;

            // Validează alegerea
            if (protocolChoice != "1" && protocolChoice != "2" && protocolChoice != "3")
            {
                Console.WriteLine("Invalid choice. Using HTTPS (2) as default.");
                protocolChoice = "2";
            }

            Console.WriteLine();
            Console.WriteLine($"Starting with protocol choice: {protocolChoice}");
            Console.WriteLine("Launching PowerShell script...");
            Console.WriteLine();

            try
            {
                // Pornește procesul PowerShell
                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = "powershell.exe",
                    Arguments = $"-ExecutionPolicy Bypass -File \"{scriptPath}\" {protocolChoice}",
                    UseShellExecute = true,
                    WorkingDirectory = Path.GetDirectoryName(scriptPath) // Setează working directory corect
                };

                Process process = new Process { StartInfo = psi };
                process.Start();

                Console.WriteLine("PowerShell script started successfully!");
                Console.WriteLine("The Agent gRPC system is now launching...");
                Console.WriteLine();
                Console.WriteLine("Press any key to close this window (note: this will NOT close the launched applications)");
                Console.ReadLine();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error launching PowerShell script: {ex.Message}");
                Console.ReadLine();
            }
        }
    }
}