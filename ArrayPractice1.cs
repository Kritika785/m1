using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2DArray
{
    public class ArrayPractice1
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Enter the number of rows");
            int rows = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter the number of columns");
            int cols = Convert.ToInt32( Console.ReadLine());

            int[,] arr = new int[rows, cols];

            Console.WriteLine("Enter the array elements");
            for(int i = 0; i< rows; i++)
            {
                for(int j = 0; j< cols; j++)
                {
                    Console.WriteLine($"Enter value : [{i},{j}]");
                    arr[i,j] = Convert.ToInt32(Console.ReadLine());
                }
            }

            Console.WriteLine("Your elements are");
           
            for(int i = 0; i<rows; i++)
            {
                for(int j = 0; j< cols; j++)
                {
                    Console.Write(arr[i, j] + " ");
                }
                Console.WriteLine( );
            }
            int sum = 0;
            for(int i = 0; i< rows; i++)
            {
                for(int j = 0; j<cols; j++)
                {
                    sum = sum + arr[i, j];
                  
                }
            
            }
            Console.WriteLine("Total sum :" + sum);

        }

        }
    }

