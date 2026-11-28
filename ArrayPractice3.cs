using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2DArray
{
    public class ArrayPractice3
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Enter the number of rows");
            int rows = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter the number of cols");
            int cols = Convert.ToInt32(Console.ReadLine());


            //array declaration
            int[,] arr = new int[rows, cols];


            //array input
            for(int i = 0; i< rows; i++)
            {
                for(int j = 0; j<cols; j++)
                {
                    Console.WriteLine($"Enter for [{i},{j}] :");
                    arr[i,j] = Convert.ToInt32(Console.ReadLine());
                }
            }

            //array printing
            for(int i = 0;i<rows; i++)
            {
                for(int j = 0; j< cols; j++)
                {
                    Console.Write(arr[i, j] + " ");
                }
                Console.WriteLine();
            }


            //even odd count
            int evenCount = 0;
            int oddCount = 0;

            for(int i = 0; i< rows;i++)
            {
                for(int j = 0; j< cols; j++)
                {
                    if (arr[i,j] %2 == 0)
                    {
                        evenCount++;
                    }
                    else
                    {
                        oddCount++;
                    }
                }
            }
            Console.WriteLine("Even count :" + evenCount);
            Console.WriteLine("Odd count : " + oddCount);


            //individual row addition
           
          for(int i = 0; i< rows; i++)
            {
                int sum = 0;
                for(int j = 0; j<cols;j++)
                {
                    sum = sum + arr[i, j];
                }
                Console.WriteLine($"Row {i} SUM :" + sum);
            }
          //individual column addition

          for(int j =0; j<cols;j++)
            {
                int sum = 0;
                for(int i = 0; i<rows;i++)
                {
                    sum = sum + arr[i,j];
                }
                Console.WriteLine("Column SUM: " + sum);
            }
            //Primary diagonal sum
            int primaryDiagonalSum = 0;
          for(int i =0; i< rows;i++)
            {
                for(int j = 0; j<=i;j++)
                {
                    if(i == j)
                    {
                        primaryDiagonalSum = primaryDiagonalSum + arr[i, j];
                    }
                }
                
            }
            Console.WriteLine("Primary Diagonal Sum :" + primaryDiagonalSum);

            //secondary diagonal sum
            int secondaryDiagonalSum = 0;
            for(int i =0; i<rows;i++)
            {
                
                    secondaryDiagonalSum = secondaryDiagonalSum + arr[i, cols - 1-i ];
                
            }
            Console.WriteLine("Secondary Diagonal Sum :" + secondaryDiagonalSum);

        }
        }
    }

