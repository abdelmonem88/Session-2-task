using System.Globalization;

namespace Session_2___task
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = [];

            string choice;

            while (true)
            {
                Console.WriteLine("P - Print numbers");
                Console.WriteLine("A - Add a number");
                Console.WriteLine("M - Display mean of the numbers");
                Console.WriteLine("S - Display the smallest number");
                Console.WriteLine("L - Display the largest number");
                Console.WriteLine("F - Find a number");
                Console.WriteLine("C - Clear the list");
                Console.WriteLine("Q - Quit");
                Console.Write("Enter your choice: ");

                choice = Console.ReadLine()?.Trim().ToUpperInvariant()?? "";

                if (string.IsNullOrEmpty(choice))
                {
                    Console.WriteLine("Unknown selection, please try again");
                    continue;
                }

                switch (choice)
                {
                    case "P":
                        if (numbers.Count == 0)
                        {
                            Console.WriteLine("[] - the list is empty");
                            return;
                        }

                        Console.WriteLine("[ " + string.Join(" ", numbers) + " ]");
                        break;

                    case "A":
                        Console.Write("Enter an integer: ");
                        string? input = Console.ReadLine();

                        if (int.TryParse(input, out int number))
                        {
                            if (numbers.Contains(number))
                            {
                                Console.WriteLine($"{number} already exists");
                            }
                            else
                            {
                                numbers.Add(number);
                                Console.WriteLine($"{number} added");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Invalid integer, please try again");
                        }
                        break;

                    case "M":
                        if (numbers.Count == 0)
                        {
                            Console.WriteLine("Unable to calculate the mean - no data");
                        }
                        else
                        {
                            double mean = numbers.Average();
                            Console.WriteLine($"The mean is {mean.ToString(CultureInfo.InvariantCulture)}");
                        }
                        break;

                    case "S":
                        if (numbers.Count == 0)
                        {
                            Console.WriteLine("Unable to determine the smallest number - list is empty");
                        }
                        else
                        {
                            Console.WriteLine($"The smallest number is {numbers.Min()}");
                        }
                        break;

                    case "L":
                        if (numbers.Count == 0)
                        {
                            Console.WriteLine("Unable to determine the largest number - list is empty");
                        }
                        else
                        {
                            Console.WriteLine($"The largest number is {numbers.Max()}");
                        }
                        break;

                    case "F":
                        Console.Write("Enter a number to find: ");
                        string? searchInput = Console.ReadLine();

                        if (!int.TryParse(searchInput, out int searchNumber))
                        {
                            Console.WriteLine("Invalid integer, please try again");
                        }
                        else
                        {
                            int index = numbers.IndexOf(searchNumber);
                            if (index >= 0)
                            {
                                Console.WriteLine($"{searchNumber} found at index {index}");
                            }
                            else
                            {
                                Console.WriteLine($"{searchNumber} was not found");
                            }
                        }
                        break;

                    case "C":
                        numbers.Clear();
                        Console.WriteLine("The list is now empty");
                        break;

                    case "Q":
                        Console.WriteLine("Goodbye");
                        return;

                    default:
                        Console.WriteLine("Unknown selection, please try again");
                        break;
                }
            }
        }
    }
}
