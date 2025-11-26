using System;

class Program
{
    static void Main()
    {
        string input;
        int sum = 0;

        Console.WriteLine("Enter positive numbers (type 'exit' to finish):");

        while (true)
        {
            input = Console.ReadLine();

            if (input.ToLower() == "exit")
            {
                break;
            }

            if (int.TryParse(input, out int number) && number > 0)
            {
                sum += number;
            }
            else
            {
                Console.WriteLine("Please enter a valid positive number.");
            }
        }

        Console.WriteLine($"The sum of the entered positive numbers is: {sum}");
    }
}

