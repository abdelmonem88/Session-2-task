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

                switch (choice)
                {
                    case "P":
                        if (numbers.Count == 0)
                        {
                            Console.WriteLine("[] - the list is empty");
                        }
                        else
                        {
                            Console.Write("[ ");
                            for (int i = 0; i < numbers.Count; i++)
                            {
                                Console.Write(numbers[i]);
                                if (i < numbers.Count - 1)
                                {
                                    Console.Write(" ");
                                }
                            }
                            Console.WriteLine(" ]");
                        }
                        break;

                    case "A":
                        Console.Write("Enter an integer: ");
                        string? input = Console.ReadLine();

                        if (int.TryParse(input, out int number))
                        {
                            bool exists = false;
                            for (int i = 0; i < numbers.Count; i++)
                            {
                                if (numbers[i] == number)
                                {
                                    exists = true;
                                    break;
                                }
                            }

                            if (exists)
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
                            int sum = 0;
                            for (int i = 0; i < numbers.Count; i++)
                            {
                                sum += numbers[i];
                            }

                            double mean = (double)sum / numbers.Count;
                            Console.WriteLine($"The mean is {mean}");
                        }
                        break;

                    case "S":
                        if (numbers.Count == 0)
                        {
                            Console.WriteLine("Unable to determine the smallest number - list is empty");
                        }
                        else
                        {
                            int smallest = numbers[0];
                            for (int i = 1; i < numbers.Count; i++)
                            {
                                if (numbers[i] < smallest)
                                {
                                    smallest = numbers[i];
                                }
                            }

                            Console.WriteLine($"The smallest number is {smallest}");
                        }
                        break;

                    case "L":
                        if (numbers.Count == 0)
                        {
                            Console.WriteLine("Unable to determine the largest number - list is empty");
                        }
                        else
                        {
                            int largest = numbers[0];
                            for (int i = 1; i < numbers.Count; i++)
                            {
                                if (numbers[i] > largest)
                                {
                                    largest = numbers[i];
                                }
                            }

                            Console.WriteLine($"The largest number is {largest}");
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
                            int index = -1;
                            for (int i = 0; i < numbers.Count; i++)
                            {
                                if (numbers[i] == searchNumber)
                                {
                                    index = i;
                                    break;
                                }
                            }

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
