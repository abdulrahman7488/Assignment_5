using System;

namespace Assignment05
{
    #region Enums
    enum DayName
    {
        Saturday,
        Sunday,
        Monday,
        Tuesday,
        Wednesday,
        Thursday,
        Friday
    }

    enum Grade
    {
        A, B, C, D, F
    }
    #endregion

    class Program
    {
        static void Main()
        {
            #region Part1_Enum_DayOfWeek
            Console.WriteLine("=== Day Of Week ===");
            Console.Write("Enter a day number (0-6): ");
            int dayNumber = int.Parse(Console.ReadLine());

            DayName day = (DayName)dayNumber;
            Console.WriteLine($"Day: {day}");

            switch (day)
            {
                case DayName.Friday:
                case DayName.Saturday:
                    Console.WriteLine("It's the Weekend");
                    break;
                default:
                    Console.WriteLine("It's a Workday");
                    break;
            }
            #endregion

            #region Part2_Array_Statistics
            Console.WriteLine("\n=== Array Statistics ===");
            Console.Write("Enter array size: ");
            int size = int.Parse(Console.ReadLine());

            int[] arr = new int[size];
            int sum = 0;

            for (int i = 0; i < size; i++)
            {
                Console.Write($"Enter element [{i}]: ");
                arr[i] = int.Parse(Console.ReadLine());
                sum += arr[i];
            }

            int max = arr[0];
            int min = arr[0];

            for (int i = 1; i < size; i++)
            {
                if (arr[i] > max) max = arr[i];
                if (arr[i] < min) min = arr[i];
            }

            double average = (double)sum / size;

            Console.WriteLine($"Sum     = {sum}");
            Console.WriteLine($"Average = {average}");
            Console.WriteLine($"Max     = {max}");
            Console.WriteLine($"Min     = {min}");

            Console.Write("Reverse = ");
            for (int i = size - 1; i >= 0; i--)
            {
                Console.Write(arr[i] + " ");
            }
            Console.WriteLine();
            #endregion

            #region Part2_Student_Grades_Matrix
            Console.WriteLine("\n=== Student Grades Matrix ===");
            int[,] grades = new int[3, 4];
            double total = 0;

            for (int i = 0; i < 3; i++)
            {
                double studentSum = 0;
                Console.WriteLine($"Enter grades for Student {i + 1}:");

                for (int j = 0; j < 4; j++)
                {
                    grades[i, j] = int.Parse(Console.ReadLine());
                    studentSum += grades[i, j];
                }

                Console.WriteLine($"Average of Student {i + 1}: {studentSum / 4}");
                total += studentSum;
            }

            Console.WriteLine($"Class Average: {total / 12}");
            #endregion

            #region Part3_Calculator
            Console.WriteLine("\n=== Calculator ===");
            Console.Write("Enter first number: ");
            double x = double.Parse(Console.ReadLine());

            Console.Write("Enter second number: ");
            double y = double.Parse(Console.ReadLine());

            Console.Write("Enter operation (+ - * /): ");
            char op = Console.ReadLine()[0];

            double result = 0;

            switch (op)
            {
                case '+': result = Add(x, y); break;
                case '-': result = Subtract(x, y); break;
                case '*': result = Multiply(x, y); break;
                case '/': result = Divide(x, y); break;
                default: Console.WriteLine("Invalid Operation"); break;
            }

            Console.WriteLine($"Result = {result}");
            #endregion

            #region Part3_Circle
            Console.WriteLine("\n=== Circle Calculator ===");
            Console.Write("Enter radius: ");
            double r = double.Parse(Console.ReadLine());

            CalculateCircle(r, out double area, out double circumference);
            Console.WriteLine($"Area = {area}");
            Console.WriteLine($"Circumference = {circumference}");
            #endregion

            #region Final_Project_Student_Manager
            Console.WriteLine("\n=== Student Grade Manager ===");
            int[] scores = new int[5];

            for (int i = 0; i < 5; i++)
            {
                Console.Write($"Enter score for Student {i + 1}: ");
                scores[i] = int.Parse(Console.ReadLine());
            }

            Console.WriteLine("\n--- Report ---");
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine($"Student {i + 1}: {scores[i]} -> Grade: {GetGrade(scores[i])}");
            }

            double avg = CalculateAverage(scores);
            GetMinMax(scores, out int minScore, out int maxScore);

            Console.WriteLine($"Average: {avg}");
            Console.WriteLine($"Highest Score: {maxScore}");
            Console.WriteLine($"Lowest Score: {minScore}");
            #endregion
        }

        #region Calculator_Methods
        static double Add(double a, double b) => a + b;
        static double Subtract(double a, double b) => a - b;
        static double Multiply(double a, double b) => a * b;

        static double Divide(double a, double b)
        {
            if (b == 0)
            {
                Console.WriteLine("Cannot divide by zero");
                return 0;
            }
            return a / b;
        }
        #endregion

        #region Circle_Method
        static void CalculateCircle(double radius, out double area, out double circumference)
        {
            area = Math.PI * radius * radius;
            circumference = 2 * Math.PI * radius;
        }
        #endregion

        #region Student_Manager_Methods
        static Grade GetGrade(int score)
        {
            if (score >= 90) return Grade.A;
            if (score >= 80) return Grade.B;
            if (score >= 70) return Grade.C;
            if (score >= 60) return Grade.D;
            return Grade.F;
        }

        static double CalculateAverage(int[] scores)
        {
            int sum = 0;
            foreach (int s in scores)
                sum += s;

            return (double)sum / scores.Length;
        }

        static void GetMinMax(int[] scores, out int min, out int max)
        {
            min = max = scores[0];
            foreach (int s in scores)
            {
                if (s < min) min = s;
                if (s > max) max = s;
            }
        }
        #endregion
    }
}
