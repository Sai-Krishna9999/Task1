
/* using System;
public class Program
{
    public static void Main()
    {
        Console.Write("Enter the Number : ");
        int i = Convert.ToInt32(Console.ReadLine());                 // EVEN OR ODD
        {

            if (i % 2 == 0)
            {
                Console.WriteLine("Number is Even");
            }
            else
            {
                Console.WriteLine("Number is Odd");

            }
        }
    }
}
*/


/* using System;
public class Program
{
    public static void Main(string[] args)
    {
        Console.Write("Enter which table you want : ");
        int num = Convert.ToInt32(Console.ReadLine());                // MULTIPLICATION TABLE upto RANGE
        Console.Write("Enter a range : ");
        int range = Convert.ToInt32(Console.ReadLine());
        for (int i = 1; i <= range; i++)
        {
            Console.WriteLine($"{num} * {i} = {num * i}");
        }
    }
}
*/



/*using System;

class Program
{
    static void Main()
    {
        int[] marks = new int[5];
        Console.WriteLine("Enter marks of 5 subjects:");

        // Taking marks input
        for (int i = 0; i < 5; i++)
        {
            Console.Write("Subject " + (i + 1) + ": ");
            marks[i] = Convert.ToInt32(Console.ReadLine());
        }

        // Count failed subjects
        int failedCount = 0;
        for (int i = 0; i < 5; i++)
        {
            if (marks[i] < 35 )
            {
                failedCount++;
            }
        }
        // Show pass or fail
        if (failedCount > 0)
        {
            Console.WriteLine($"\nResult: FAIL ({failedCount} subject(s) failed)");
        }
        else
        {
            Console.WriteLine("\nResult: PASS");
        }

        // Calculate average
        int total = 0;
        for (int i = 0; i < 5; i++)
        {
            total += marks[i];
        }

        double average = total / 5.0;
        Console.WriteLine("Average Marks: " + average);

        // Award class BASED ONLY ON AVERAGE
        Console.Write("Class Awarded: ");
        if (average >= 75)
            Console.WriteLine("DISTINCTION");
        else if (average >= 60)
            Console.WriteLine("FIRST CLASS");
        else if (average >= 50)
            Console.WriteLine("SECOND CLASS");
        else if (average >= 35)
            Console.WriteLine("THIRD CLASS");
        else
            Console.WriteLine("NO CLASS");
    }
}

*/

/* using System;
public class TwotableByUsingForLoop
{
    public static void Main()
    {
        for (int i = 1; i <= 10; i++)
        {
            Console.WriteLine($"2 * {i} = {2 * i}");
        }
    }

}
*/

/* using System;
public class  TwoTableByUsingWhileLoop
{
    public static void Main()
    {
        int i = 1;
        while (i <= 10)
        {
            Console.WriteLine($"2 * {i} = {2 * i}");
            i++;
        }
    }

}
*/

using System;
public class TwoTableByUsingDoWhileLoop
{
    public static void Main()
    {
        int table = 2;
        int i = 1;
        do
        {

            Console.WriteLine($"{table} * {i} = {table*i}");
            i++;
        } while (i <= 10);
    }
}   







