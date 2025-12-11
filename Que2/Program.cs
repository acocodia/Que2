using System;
using Que2;

class Program 
{
    public static void Main()
    { 
        Console.WriteLine("---File Extension Information System---\n");
                Console.WriteLine("Enter a file extension (e.g., .mp4, .pdf, .png).");
                Console.WriteLine("Type 'exit' to close the program.\n");

                while (true)
                {
                    Console.Write("Enter file extension: ");
                    string input = Console.ReadLine().Trim();

                   
                    if (input.Equals("exit", StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine("\nGoodbye!");
                        break;
                    }
                    if (!input.StartsWith("."))
                    {
                        Console.WriteLine("Invalid format. Extensions must start with a dot (e.g., .mp3).\n");
                        continue;
                    } 
                    if (Extension.Extensions.ContainsKey(input))
                    {
                        Console.WriteLine($"Extension {input}: {Extension.Extensions[input]}\n");
                    }
                    else
                    {
                        Console.WriteLine($"Unknown extension: {input}");
                        Console.WriteLine("No information found. Please try another extension.\n");
                    }
                }
            
        

    }
   
}