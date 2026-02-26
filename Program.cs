using System.Security.Cryptography.X509Certificates;

namespace Topic_7._1___While_Loops
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Part2();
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
        public static void Part2()
        {
            Random Genorator = new Random();
            int num, guess, tries;
            num = Genorator.Next(101);
           
            bool done = false;
            tries = 5;
            
            Console.WriteLine("Try to guess my random number. From 0-100.");
            int.TryParse(Console.ReadLine(), out guess);
            while (!done)
            {
                while (num != guess)
                {
                    Console.WriteLine("Try Again");
                    int.TryParse(Console.ReadLine(), out guess);
                    tries--;
                    if (guess == num)
                    {
                        Console.WriteLine("Congragulations you got it!");
                        done = true;
                    }
                    if (guess > num)
                    {
                        Console.WriteLine("Too high");
                    }
                    if (guess < num)
                    {
                        Console.WriteLine("Too low");
                    }
                    
                    if (tries == 0)
                    { done =true; }
                }
            }
            Console.WriteLine("good job");
        }
        public static void Part3()
        {
            bool done = false; // We can set this to ‘true’ to end the loop
            int entry = 12345, tries = 3, pin = 0;
            Console.WriteLine("WELCOME TO THE BANK OF ALDWORTH.");
            while (!done)
            {
                Console.WriteLine("ENTER YOUR PIN: ");
                while (!Int32.TryParse(Console.ReadLine(), out pin))
                    Console.WriteLine("Please enter a valid number");
                
                tries--;
                if (pin == entry)
                {
                    Console.WriteLine("Pin Accepted.");
                    done = true; // This ends the loop
                }
                else if (tries == 0)
                {
                    Console.WriteLine("Too many incorrect tries. Access denied");
                    done = true; // This ends the loop
                }
                if (tries > 1 || tries == 0)
                {
                    Console.WriteLine("You have " + tries + " tries left");
                }
                if (tries == 1)
                { Console.WriteLine(" You have " + tries + " try left."); }
            }
        }

    }
}
