using System;

class Program
{
    static void Main()
    {
        int[] ages = new int[20];
        int total = 0, min = int.MaxValue, max = int.MinValue;
        int countUnder18 = 0, count18to35 = 0, count36to60 = 0, countOver60 = 0;

        Console.WriteLine("Enter 20 age responses:");

        for (int i = 0; i < 20; i++)
        {
            Console.Write("Enter age #" + (i + 1) + ": ");
            int age = int.Parse(Console.ReadLine());

            ages[i] = age;
            total += age;

            // Track min and max
            if (age < min) min = age;
            if (age > max) max = age;

            // Count age brackets
            if (age < 18) countUnder18++;
            else if (age <= 35) count18to35++;
            else if (age <= 60) count36to60++;
            else countOver60++;
        }

        double average = total / 20.0;

        // Output results
        Console.WriteLine("\nSurvey Results:");

        Console.WriteLine(" Average Age     : {0,5:F1}", average);
        Console.WriteLine(" Youngest Age    : {0,5}", min);
        Console.WriteLine(" Oldest Age      : {0,5}", max);

        Console.WriteLine(" Age Bracket      Count");
       
        Console.WriteLine(" Under 18         {0,6}", countUnder18);
        Console.WriteLine(" 18 to 35         {0,6}", count18to35);
        Console.WriteLine(" 36 to 60         {0,6}", count36to60);
        Console.WriteLine(" Over 60          {0,6}", countOver60);
      
    }
}

