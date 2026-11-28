using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2DArray
{
    //take array print array calculate sum finf max;
    public class ArrayPractice2
    {

        public static void Main(string[] args)
        {
            Console.WriteLine("Enter teh number of rows");
            int rows = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter the number of columns");
            int cols = Convert.ToInt32(Console.ReadLine());

            int[,] arr = new int[rows, cols];


            //input portion
            for(int i = 0;i < rows; i++)
            {
                for(int j = 0 ; j< cols; j++)
                {
                    Console.WriteLine($"Enter array :[{i},{j}] :");
                    arr[i, j] = Convert.ToInt32(Console.ReadLine());

                }
            }
            //printing portion
            for(int i = 0; i< rows; i++)
            {
                for(int j = 0; j< cols; j++)
                {
                    Console.Write(arr[i,j] + " ");
                }
                Console.WriteLine();
            }
            //sum portion
            int sum = 0;
            for(int i = 0; i<rows;i++)
            {
                for(int j =0; j<cols; j++)
                {
                    sum = sum + arr[i, j];
                }
            }
            Console.WriteLine("SUM: " + sum);

            int max = arr[0, 0];
            for(int i = 0;i<rows;i++)
            {
                for(int j = 0; j<cols; j++)
                {
                    if (arr[i,j] > max)
                    {
                        max = arr[i, j];
                    }
                }
            }
            Console.WriteLine("MAX: " + max);
        }
       
    }
}
