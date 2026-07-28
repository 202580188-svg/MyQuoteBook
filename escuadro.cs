Practice 01.1
using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter a number: ");
        int number = Convert.ToInt32(Console.ReadLine());

        if (number % 2 == 0)
        {
            Console.WriteLine("The number " + number + " is even.");
        }
    }
}

Practice 01.2
using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter a number: ");
        int number = Convert.ToInt32(Console.ReadLine());

        if (number >= 0)
        {
            Console.WriteLine("The number " + number + " is positive.");
        }
        else
        {
            Console.WriteLine("The number " + number + " is negative.");
        }
    }
}

Practice 01.3
using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter your age: ");
        int age = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter your monthly income: ");
        double income = Convert.ToDouble(Console.ReadLine());

        if (age >= 25 && age <= 35 && income > 50000)
        {
            Console.WriteLine("Young Professional");
        }
        else if (age >= 36 && age <= 55 && income > 70000)
        {
            Console.WriteLine("Middle-Aged Professional");
        }
        else if (age >= 56 && income < 30000)
        {
            Console.WriteLine("Senior Citizen");
        }
        else
        {
            Console.WriteLine("Other");
        }
    }
}
Practice 01.4
using System;

public class HelloWorld
{
    public static void Main(string[] args)
    {
        int failed = 49;
      int pass = 50;
      if (pass>49){
      Console.Write("Enter your grade:");
      int score=Convert.ToInt32(Console.ReadLine());
      if (score>=50)
      Console.WriteLine("You pass");
      else
      Console.WriteLine("You failed");
    }
      }
}

Practice 01.5

using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Circle Calculator ===");
        Console.WriteLine("A - Compute Area");
        Console.WriteLine("P - Compute Perimeter");
        Console.WriteLine("X - Exit");
        Console.Write("Enter your choice: ");

        char choice = Char.ToUpper(Convert.ToChar(Console.ReadLine()));

        if (choice == 'X')
        {
            Console.WriteLine("Exiting the application...");
        }
        else if (choice == 'A')
        {
            Console.Write("Enter the radius: ");
            double radius = Convert.ToDouble(Console.ReadLine());

            double area = Math.PI * radius * radius;

            Console.WriteLine("Area of the circle = " + area);
        }
        else if (choice == 'P')
        {
            Console.Write("Enter the radius: ");
            double radius = Convert.ToDouble(Console.ReadLine());

            double perimeter = 2 * Math.PI * radius;

            Console.WriteLine("Perimeter of the circle = " + perimeter);
        }
        else
        {
            Console.WriteLine("Invalid choice!");
        }
    }
}
