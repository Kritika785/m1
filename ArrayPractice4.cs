using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2DArray
{

    //take value, print value ,total sum, maximum ,row wise sum ,colimn wise sum, primary diagonal sum ,and secondary diagaonal sum
    public class ArrayPractice4
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Enter the number of rows");
            int rows = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter the number of columns");
            int cols = Convert.ToInt32(Console.ReadLine());

            int[,] arr = new int[rows, cols];

            //array input
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    Console.WriteLine($"Enter array[{i},{j}]");
                    arr[i, j] = Convert.ToInt32(Console.ReadLine());
                }
            }


            //array printing
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    Console.Write(arr[i, j] + " ");
                }
                Console.WriteLine();
            }

            //total sum
            int sum = 0;
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    sum = sum + arr[i, j];
                }
            }
            Console.WriteLine("Total Sum :" + sum);

            //maximum
            int max = arr[0, 0];
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols;j++)
                {
                    if (arr[i, j] > max)
                    {
                        max = arr[i, j];
                    }
                }
            }
            Console.WriteLine("Max: " + max);


            //row wise sum
            for(int i = 0; i<rows; i++)
            {
                int rowSum = 0;
                for(int j = 0; j<cols;j++)
                {
                    rowSum = rowSum + arr[i, j];
                }
                Console.WriteLine("Row Sum : " +rowSum);
            }


            //column wise sum
            for (int j = 0; j<cols;j++)
            {
                int columsum = 0;
                for(int i = 0; i<rows;i++)
                {
                    columsum = columsum + arr[i, j];
                }
                Console.WriteLine("Column Sum : " + columsum);
            }

            if (rows == cols)
            {
                //primary diagonal sum
                int primarySum = 0;
                for (int i = 0; i < rows; i++)
                {
                    primarySum = primarySum + arr[i, i];
                }
                Console.WriteLine("Primary Sum:" + primarySum);


                //secondary diagonal sum
                int secondarySum = 0;
                for (int i = 0; i < rows; i++)
                {
                    secondarySum = secondarySum + arr[i, cols - 1 - i];
                }
                Console.WriteLine("Diagonal Sum :" + secondarySum);
            }
            else
            {
                Console.WriteLine("For diagonal you need a square matrix");
            }
        }
    }
}