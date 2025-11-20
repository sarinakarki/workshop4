namespace Week4
{
    using System;

    class Program
    {
        static void Main(string[] args)
        {


            //Task 1............................................................................................
            // Create first object
            Student s1 = new Student();
            s1.name = "Sarina";
            s1.age = 21;
            s1.course = "BIT";

            // Create second object
            Student s2 = new Student();
            s2.name = "Safala";
            s2.age = 22;
            s2.course = "BIT";

            // Display values
            Console.WriteLine("---- Student 1 Details ----");
            Console.WriteLine("Name: " + s1.name);
            Console.WriteLine("Age: " + s1.age);
            Console.WriteLine("Course: " + s1.course);

            Console.WriteLine("\n---- Student 2 Details ----");
            Console.WriteLine("Name: " + s2.name);
            Console.WriteLine("Age: " + s2.age);
            Console.WriteLine("Course: " + s2.course);

            // Print static field
            Console.WriteLine("\nCollege Name (Static Field): " + Student.collegeName);









            //Task 2............................................................................................
            // Create object of Calculator
            Calculator calc = new Calculator();

            // Call PrintWelcome()
            calc.PrintWelcome();

            // Call Add()
            int sum = calc.Add(10, 20);
            Console.WriteLine("Addition: " + sum);

            // Call Multiply() with 2 parameters
            int product1 = calc.Multiply(5, 4);
            Console.WriteLine("Multiplication (5 * 4): " + product1);

            // Call Multiply() with 1 parameter (uses default value 1)
            int product2 = calc.Multiply(7);
            Console.WriteLine("Multiplication (7 * default 1): " + product2);





            //Task 3............................................................................................
            // Create object of ParameterDemo
            ParameterDemo demo = new ParameterDemo();

            // 1. Call Increase(ref int)
            int value = 20;
            demo.Increase(ref value);
            Console.WriteLine("After Increase: " + value);

            // 2. Call GetFullName(out string)
            string fullName;
            demo.GetFullName(out fullName);
            Console.WriteLine("Full Name: " + fullName);

            // 3. Call SumAll(params int[])
            int total = demo.SumAll(5, 10, 20, 30);
            Console.WriteLine("Sum of all numbers: " + total);



            //Task 4..............................................................................................
            // Object using default constructor
            Player p1 = new Player();

            Console.WriteLine("Player 1 Details:");
            Console.WriteLine("Name: " + p1.playerName);
            Console.WriteLine("Level: " + p1.level);
            Console.WriteLine("Health: " + p1.health);
            Console.WriteLine();

            // Object using parameterized constructor
            Player p2 = new Player("Sarina", 10, 100);

            Console.WriteLine("Player 2 Details:");
            Console.WriteLine("Name: " + p2.playerName);
            Console.WriteLine("Level: " + p2.level);
            Console.WriteLine("Health: " + p2.health);





            //Task 5................................................................................

            //part 1: Enum
            Console.Write("Enter a day (e.g., Sunday): ");
            string inputDay = Console.ReadLine().Trim().ToLower();

            DayType dayType;

            if (inputDay == "friday" || inputDay == "saturday")
            {
                dayType = DayType.Weekend;
            }
            else
            {
                dayType = DayType.Weekday;
            }

            Console.WriteLine("It is: " + dayType);
            Console.WriteLine();

            // PART 2: Record Book

            Book book1 = new Book("The Alchemist", "Paulo Coelho", 499.99);

            Book book2 = book1 with { title = "Mastery", price = 599.50 };

            Console.WriteLine("Book 1 Details:");
            Console.WriteLine(book1);
            Console.WriteLine();

            var (title, author, price) = book2;

            Console.WriteLine("Book 2 Details (Deconstructed):");
            Console.WriteLine($"Title: {title}");
            Console.WriteLine($"Author: {author}");
            Console.WriteLine($"Price: {price}");




            // Task 6...............................................................
            Console.Write("Enter marks: ");
            int.TryParse(Console.ReadLine(), out int marks);

            Console.Write("Enter total: ");
            int.TryParse(Console.ReadLine(), out int totalMarks);

            // Create object of Calculation class
            Calculation percentCalc = new Calculation();

            // BREAKPOINT 1: before calculation
            double percentage = percentCalc.GetPercentage(marks, totalMarks);

            // BREAKPOINT 2: after calculation
            Console.WriteLine("Percentage: " + percentage);


        }
    }
}


