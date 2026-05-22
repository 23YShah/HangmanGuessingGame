using System.Xml.Schema;

namespace HangmanGuessingGame
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] potentialwords = ["smile", "wrong", "frame", "sharp", "force", "organ","nymph", "visual", "killer", "avenue", "bronze", 
                                      "pepper","quaint", "pastel", "protest", "tourist", "fashion", "initial", "applaud" , "version", "variant", "environment", "triangle", "emotion", "irrelevance"];

            //RANDOM NUMBER
            Random rnd = new Random();
            int randomwordint = rnd.Next(0, 25);

            //MISCELLANEOUS
            string wordtoguess = potentialwords[randomwordint];
            bool wordfound = false;
            char asterisksymbol = Convert.ToChar("*");
            int userguesses = 0;    

            //SHOWN TO THE USER AS THEIR PROGRESS
            char[] userguessingboard = new char[wordtoguess.Length];
            for (int i = 0; i < userguessingboard.Length; i++)
            {
                userguessingboard[i] = '*';
            }

            Console.WriteLine("Your word is " + wordtoguess.Length + " letters long, guess 1 (lowercase) letter at a time to find the word.");

            while (wordfound == false)
            {
                int foundletters = 0;
                Console.WriteLine();

                Console.WriteLine("Current Word State: ");

                //USER GUESSES A LETTER
                for (int i = 0; i < userguessingboard.Length; i++)
                {
                    Console.Write(userguessingboard[i]);
                }
                Console.WriteLine();
                Console.WriteLine();
                userguesses++;
                Console.WriteLine("Guess a new letter (Letter number " + userguesses + ").");
                char userletter = Convert.ToChar(Console.ReadLine());
                
                
                //CHECKS IF LETTER IS RIGHT
                for (int i = 0; i < userguessingboard.Length; i++)
                {
                    if (wordtoguess[i] == userletter)
                    {
                        userguessingboard[i] = userletter;
                    }
                }

                //CHECKS IF ALL LETTERS ARE REVEALED
                for(int i = 0;i < userguessingboard.Length; i++)
                {
                    if (userguessingboard[i] != asterisksymbol)
                    {
                        foundletters++;
                    }
                }

                //ALLOWS USER TO ESCAPE WHILE LOOP AFTER COMPLETING
                if (foundletters == userguessingboard.Length)
                {
                    wordfound = true;
                }
            }

            Console.WriteLine();
            Console.WriteLine("Well done, you found the word, '" + wordtoguess + "' in " + userguesses + " guesses!");

        }
    }
}
