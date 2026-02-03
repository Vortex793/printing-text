namespace printing_text
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            Console.ForegroundColor = ConsoleColor.Yellow;
            //Console.WriteLine("My name is curtis");
            Console.WriteLine();
            Console.Write("Computers");
            Console.WriteLine(" Rule");
            Console.WriteLine("Press ENTER to continue");
            Console.ReadLine();
            Console.BackgroundColor = ConsoleColor.Green;

            
            Console.Clear();
            
            Console.WriteLine("My favourite food is pizza");
            Console.ResetColor();
        }
    }
}

