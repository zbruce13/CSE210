using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Clear();
        Console.WriteLine("Welcome to the Scripture Memorizer Program!\n");

        Console.WriteLine("Choose a difficulty level:");
        Console.WriteLine("1 - Easy (hide 2 words each time)");
        Console.WriteLine("2 - Medium (hide 4 words each time)");
        Console.WriteLine("3 - Hard (hide 6 words each time)");

        // ✅ SAFE INPUT (doesn't crash if user hits enter)
        int difficulty;
        while (true)
        {
            Console.Write("Enter number: ");
            string input = Console.ReadLine();

            if (int.TryParse(input, out difficulty) && difficulty >= 1 && difficulty <= 3)
                break;

            Console.WriteLine("\nInvalid input. Please enter 1, 2, or 3.\n");
        }

        int wordsToHide = difficulty == 1 ? 2 : difficulty == 2 ? 4 : 6;

        // ✅ Reference + Scripture setup
        Scripture scripture = new Scripture(
            new Reference("Proverbs", 3, 5, 6),
            "Trust in the Lord with all thine heart; and lean not unto thine own understanding. In all thy ways acknowledge him, and he shall direct thy paths."
        );

        // ✅ Loop until quit or all words are hidden
        while (true)
        {
            Console.Clear();
            Console.WriteLine(scripture.GetDisplayText());
            Console.WriteLine("\nPress ENTER to hide words or type 'quit' to exit.");
            string input = Console.ReadLine();

            if (input == "quit")
                break;

            bool allHidden = scripture.HideRandomWords(wordsToHide);

            if (allHidden)
            {
                Console.Clear();
                Console.WriteLine(scripture.GetDisplayText());
                Console.WriteLine("\nAll words hidden — Awesome job!");
                break;
            }
        }
    }
}
