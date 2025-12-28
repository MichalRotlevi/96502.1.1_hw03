using System;

public class Program
{
    // a. set delegate
    public delegate double BinaryOperation(double x, double y);

    // b. static function
    public static double Add(double x, double y)
    {
        return x + y;
    }

    public static double Subtract(double x, double y)
    {
        return x - y;
    }

    public static double Multiply(double x, double y)
    {
        return x * y;
    }

    // c. function that takes delegate as parameter
    public static double ApplyOperation(BinaryOperation bOp, double a, double b)
    {
        return bOp(a, b);
    }

    // d. Main function
    public static void Main()
    {
        double a = 6, b = 3;
        Console.WriteLine("Operations on {0} and {1}:", a, b);
        Console.WriteLine("Add: "+ApplyOperation(Add, a, b));       
        Console.WriteLine("Diff: "+ApplyOperation(Subtract, a, b));  
        Console.WriteLine("Multi: "+ApplyOperation(Multiply, a, b));  
    }
}
