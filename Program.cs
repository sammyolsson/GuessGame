using System.Diagnostics;
using System.Reflection.Metadata.Ecma335;

namespace GuessGame
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random random = new Random();
            int correctNumber = random.Next(1, 101);

            while (true)
            {
                int guess = GuessNumber();

                if (guess == correctNumber)
                {
                    break;
                }
                else if (guess > correctNumber)
                {
                    Console.WriteLine("Du gissade för mycket");
                }
                else if (guess < correctNumber)
                {
                    Console.WriteLine("Du gissade för lite");
                }
            }

            Console.WriteLine("Grattis! Du gissade rätt!");
        }

        /// <summary>
        /// Let the user guess a number 
        /// </summary>
        /// <returns>The number that the user guessed</returns>
        static int GuessNumber()
        {
            Console.WriteLine("Gissa ett nummer");
            string input = Console.ReadLine();
            int guess = int.Parse(input);

            return guess;
        }
    }
}
