namespace Topic_7._1___While_Loops
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Part1();
        }
        public static void Part1()
        {
            //while (true)
            //    Console.WriteLine("Are we there yet?");

            int pin = 12345;
            int entry;
            Console.WriteLine("WELCOME TO THE BANK OF Arnett.");
            Console.Write("ENTER YOUR PIN: ");
            int.TryParse(Console.ReadLine(), out entry);
            Console.WriteLine();
            while (entry != pin)
            {
                Console.WriteLine("INCORRECT PIN. TRY AGAIN.");
                Console.Write("ENTER YOUR PIN: ");
                int.TryParse(Console.ReadLine(), out entry);
                Console.WriteLine();
            }
            Console.WriteLine("PIN ACCEPTED. YOU NOW HAVE ACCESS TO YOUR ACCOUNT.");




        }
    }
}
