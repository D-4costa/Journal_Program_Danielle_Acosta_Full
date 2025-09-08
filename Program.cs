using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // New features implemented:
        // - Mood tracking per entry
        // - Delete last entry option
        // - Search entries by keyword
        // - Clearer menu structure

        Journal journal = new Journal();
        Random rng = new Random();
        List<string> prompts = new List<string>
        {
            "What made you smile today?",
            "What challenge did you face today?",
            "What are you grateful for today?",
            "What did you learn today?"
        };

        while (true)
        {
            Console.WriteLine("\n===== JOURNAL MENU =====");
            Console.WriteLine("1. Write a new entry");
            Console.WriteLine("2. Show all entries");
            Console.WriteLine("3. Save journal to file");
            Console.WriteLine("4. Load journal from file");
            Console.WriteLine("5. Search entries");
            Console.WriteLine("6. Delete last entry");
            Console.WriteLine("7. Quit");
            Console.Write("Select an option: ");

            if (!int.TryParse(Console.ReadLine(), out int option))
            {
                Console.WriteLine("Invalid input.\n");
                continue;
            }

            Console.WriteLine();

            switch (option)
            {
                case 1:
                    string prompt = prompts[rng.Next(prompts.Count)];
                    Console.WriteLine($"Prompt: {prompt}");
                    Console.Write("Your answer: ");
                    string answer = Console.ReadLine();
                    Console.Write("Your mood: ");
                    string mood = Console.ReadLine();

                    Entry entry = new Entry(prompt, answer, mood);
                    journal.Add(entry);
                    Console.WriteLine("Entry added.\n");
                    break;

                case 2:
                    journal.Display();
                    break;

                case 3:
                    Console.Write("Enter filename to save: ");
                    string saveFile = Console.ReadLine();
                    journal.Save(saveFile);
                    break;

                case 4:
                    Console.Write("Enter filename to load: ");
                    string loadFile = Console.ReadLine();
                    journal.Load(loadFile);
                    break;

                case 5:
                    Console.Write("Enter keyword to search: ");
                    string keyword = Console.ReadLine();
                    journal.Search(keyword);
                    break;

                case 6:
                    journal.DeleteLast();
                    break;

                case 7:
                    return;

                default:
                    Console.WriteLine("Invalid choice. Try again.");
                    break;
            }
        }
    }
}
