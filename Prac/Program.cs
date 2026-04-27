using System;

namespace Prac
{
    class Program
    {
        static void Main(string[] args)
        {
            //Nested loops == Loops inside of other loops
            //               Uses vary. Used a lot in sorting algorithms

            
            Console.WriteLine("How many rows!: ");
            int rows = Convert.ToInt32(Console.ReadLine());
            
            Console.WriteLine("How many columns!: ");
            int columns = Convert.ToInt32(Console.ReadLine());
            
            Console.WriteLine("what symbol or Character!: ");
            String symbol = Console.ReadLine().ToUpper();

            for (int i = 0; i < rows; i++) 
            {
                for (int j = 0; j < columns; j++)
                {
                    Console.Write(symbol);
                }
                Console.WriteLine();
            }
            
            
            
        }
    }
}

