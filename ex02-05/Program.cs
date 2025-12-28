using System;

public class ArrayProcessor
{
    // Delegate that represents an action on a single double value
    public delegate void UnaryAction(double x);

    // Iterates over the array and applies the given action to each element
    public static void ProcessArray(double[] arr, UnaryAction action)
    {
        foreach (double x in arr)
        {
            action(x);
        }
    }
}

// Class responsible for calculating the sum
public class SumCalculator
{
    public double Sum { get; private set; } = 0;

    // Adds a single value to the running sum
    public void AddToSum(double x)
    {
        Sum += x;
    }
}

// Class responsible for calculating the maximum value
public class MaxCalculator
{
    public double Max { get; private set; } = double.MinValue;

    // Updates the maximum if the current value is larger
    public void CheckMax(double x)
    {
        if (x > Max)
            Max = x;
    }
}

public class Program
{
    public static void Main()
    {
        // Create a random array
        Random rnd = new Random();
        double[] arr = new double[10];
        for (int i = 0; i < arr.Length; i++)
        {
            arr[i] = rnd.NextDouble() * 100;
        }

        // Display the original array before any calculation
        Console.WriteLine("Original array:");
        foreach (double x in arr)
        {
            Console.Write($"{x:F2} ");
        }
        Console.WriteLine("\n");

        // Calculate sum using a class
        SumCalculator sumCalc = new SumCalculator();
        ArrayProcessor.ProcessArray(arr, sumCalc.AddToSum);
        Console.WriteLine("Sum = " + sumCalc.Sum);

        // Calculate maximum using a class
        MaxCalculator maxCalc = new MaxCalculator();
        ArrayProcessor.ProcessArray(arr, maxCalc.CheckMax);
        Console.WriteLine("Max = " + maxCalc.Max);

        // Lambda and closure: sum calculation
        double sum = 0;
        ArrayProcessor.ProcessArray(arr, x => sum += x);
        Console.WriteLine("Lambda Sum = " + sum);

        // Lambda and closure: maximum calculation
        double max = double.MinValue;
        ArrayProcessor.ProcessArray(arr, x =>
        {
            if (x > max)
                max = x;
        });
        Console.WriteLine("Lambda Max = " + max);
    }
}
