using System.Runtime.InteropServices;
using System;

class Program
{
    static void Main(string[] args)
    {


        Console.WriteLine("Numerical calculator");

        Console.Write("Enter your first number: ");
        float number_1 = float.Parse(Console.ReadLine());

        Console.Write("Enter your second number: ");
        float number_2 = float.Parse(Console.ReadLine());

        while (true)
        {
            if (number_2 == 0)
            {
                Console.WriteLine("Division by zero is not allowed. Please enter a non-zero second number.");
                Console.Write("Enter your second number: ");
                number_2 = float.Parse(Console.ReadLine());
            }
            else
            {
                break;
            }
        }

        Console.WriteLine("Select one of the following arithmetic operations based on the number assigned to the arithmetic operation: ");
        Console.WriteLine("1.Addition");
        Console.WriteLine("2.Subtraction ");
        Console.WriteLine("3.Multiplication ");
        Console.WriteLine("4.Division ");

        Console.Write("Select arithmetic operation (1/2/3/4): ");
        int choice = int.Parse(Console.ReadLine());

        if (choice == 1)
        {
            float sum = number_1 + number_2;
            Console.WriteLine($"The result of the addition is: {sum}");
        }
        else if (choice == 2)
        {
            float difference = number_1 - number_2;
            Console.WriteLine($"The result of the subtraction is: {difference}");
        }
        else if (choice == 3)
        {
            float product = number_1 * number_2;
            Console.WriteLine($"The result of the multiplication is: {product}");
        }
        else if (choice == 4)
        {
            float quotient = number_1 / number_2;
            Console.WriteLine($"The result of the division is: {quotient}");
        }
        else
        {
            Console.WriteLine("Invalid input");
        }
    }
}