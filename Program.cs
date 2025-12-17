using System.Runtime.Intrinsics.Arm;

namespace WorkSpace
{
    class Helper
    {
        public static int[] Akser()
        {
            int[] userInputArray = new int[6];

            string[] textToChoose =
            {
        "Die Situation beobachten und sichergehen, dass jemand wirklich Gewalt anwendet",
        "Dem Opfer geistige Unterstützung zu leisten",
        "Merkmale des Täters einprägen",
        "Sich Hilfe holen",
        "Die Polizei um Unterstützung zu bieten",
        "Als Zeuge aussagen"
    };

            for (int i = 0; i < userInputArray.Length; i++)
            {
                Console.Clear();

                for (int k = 0; k < textToChoose.Length; k++)
                {
                    Console.ForegroundColor = ConsoleColor.Gray;

                    if (userInputArray.Contains(k + 1))
                        Console.ForegroundColor = ConsoleColor.Yellow;

                    Console.WriteLine($"{k + 1}.{textToChoose[k]}");
                }
                Console.ResetColor();
                Console.WriteLine();

                int value;
                bool valid;

                do
                {
                    Console.Write($"Enter your {i + 1}. Guess (0 = zurück): ");
                    valid = int.TryParse(Console.ReadLine(), out value);

                    if (!valid)
                    {
                        Console.WriteLine("Please enter a valid number!");
                    }
                    else if (value == 0 && i > 0)
                    {
                        
                        for (int j = i - 1; j < userInputArray.Length; j++)
                            userInputArray[j] = 0;

                        i -= 2; 
                        valid = false;
                        break;
                    }
                    else if (value < 1 || value > 6)
                    {
                        Console.WriteLine("Unmögliche Variante");
                        valid = false;
                    }
                    else if (userInputArray.Contains(value))
                    {
                        Console.WriteLine("You've already entered this number!");
                        valid = false;
                    }

                } while (!valid);

                if (valid)
                    userInputArray[i] = value;
            }

            return userInputArray;
        }

        public static void RightOrder(int[] rightAnswer, string[] textToChoose)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Richtige Reinfolge: ");
            Console.WriteLine();
            Console.ResetColor();
            for (int i = 0; i < rightAnswer.Length; i++)
            {
                Console.WriteLine($"{i + 1}.{textToChoose[rightAnswer[i] - 1]}");
                Thread.Sleep(100);
            }
        }
        public static void UserOrder(int[] userInputArray, int[] rightAnswer, string[] textToChoose)
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine();
            Console.WriteLine("Eures Reinfolge: ");
            Console.WriteLine();
            Console.ResetColor();

            for (int i = 0; i < userInputArray.Length; i++)
            {
                if (userInputArray[i] == rightAnswer[i])
                    Console.ForegroundColor = ConsoleColor.Green;
                else
                    Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"{i + 1}.{textToChoose[userInputArray[i] - 1]}");
                Console.ResetColor();
            }
        }
        public static void TheEnd()//noch nicht fertig
        {
            ConsoleKeyInfo key = Console.ReadKey(true);

            if (key.Key == ConsoleKey.Enter)
            {
                Console.WriteLine("Danke fur eure aufmerksamkeit");
                string[] text = { "Text/Idee - Elias", "Code - Artem", "Gesicht des Unternehmens - Bogdan" };
                foreach(string c in text)
                {
                    for(int i = 0; i < c.Length; i++)
                    {
                        Console.Write(c[i]);
                        Thread.Sleep(100);
                    }
                    Console.WriteLine();
                    
                }
            }
        }

    }
    class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Hello bla bla bla");
            Console.WriteLine();
            string[] textToChoose = { "Die Situation beobachten und sichergehen, dass jemand wirklich Gewalt anwendet (sich selbst nicht in Gefahr bringen) ",
                "Dem Opfer geistige Unterstützung zu leisten ",
                "Merkmale des Täters einprägen ",
                "Sich Hilfe holen ",
                "Die Polizei um Unterstützung zu bieten ",
                "Als Zeuge aussagen "
            };
           

            for (int i = 0; i < textToChoose.Length; i++)
            {  
                Console.WriteLine($"{i + 1}.{textToChoose[i]}");
            }
            Console.WriteLine();

            int[] userInputArray = Helper.Akser();

            int[] rightAnswer = { 1, 5, 4, 3, 2, 6 };

            Console.WriteLine();
            Helper.RightOrder(rightAnswer, textToChoose);

            Helper.UserOrder(userInputArray, rightAnswer, textToChoose);

            Helper.TheEnd();

        }
    }
}

