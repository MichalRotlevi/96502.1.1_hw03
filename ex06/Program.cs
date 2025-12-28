using System;

public class Operations
{
    public static int Add(int x, int y)
    {
        return x + y;
    }
    public static int Multiply(int x, int y)
    {
        return x * y;
    }
}
public class OperationTable
{
    public delegate int IntBinaryOpration(int x, int y);
    int start_row;
    int end_row;
    int start_col;
    int end_col;
    IntBinaryOpration operation;

    public OperationTable(int sr, int er, int sc, int ec, IntBinaryOpration op)
    {
        start_row = sr;
        end_row = er;
        start_col = sc;
        end_col = ec;
        operation = op;
    }

    // Print method uses the object's fields
    public void print_screen()
    {
        for (int i = start_row; i <= end_row; i++)
        {
            for (int j = start_col; j <= end_col; j++)
            {
                Console.Write("{0,5}", operation(i, j));
            }
            Console.WriteLine();
        }
    }

    public static void Main()
    {

        OperationTable ot1 = new OperationTable(0, 5, 0, 5, Operations.Add);
        Console.WriteLine("Addition Table:");
        ot1.print_screen();

        OperationTable ot2 = new OperationTable(1, 10, 1, 10, Operations.Multiply);
        Console.WriteLine("Multiplion Table:");
        ot2.print_screen();

    }
}