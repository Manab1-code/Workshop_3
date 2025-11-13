using System;

namespace OperatorTask1
{
    class Program
    {
        static void Main(string[] args)
        {
            Operators op = new Operators();

            op.Add(20, 5);
            op.Subtract(20, 5);
            op.Multiply(20, 5);
            op.Divide(20, 5);
            op.OddEvenFinder(7);
        }
    }
}