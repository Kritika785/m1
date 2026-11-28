using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2DArray
{
    public class ArrayPractice5
    {
        public static void Main(string[] args)
        {
            int[,] arr =
           {
                 { 10,20,30},
                 { 40,50,60},
                 { 70,80,90}
           };
            int rows = 3;
            int cols = 3;

            Console.Write("Enter row index:");
            int i = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter column index");
            int j = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Selected values :" +arr[i, j]);
            int sum = 0;
          
                    if(i-1>=0 && j-1 >=0)
                    {
                        Console.WriteLine(arr[i - 1, j - 1]);
                        sum = sum + arr[i - 1, j - 1];
                    }

                    if(i-1 >=0 && j+1<cols)
                    {
                        Console.WriteLine(arr[i - 1, j + 1]);
                        sum = sum + arr[i - 1, j + 1];
                    }

                    if(i+1 <rows && j-1 >=0)
                    {
                        Console.WriteLine(arr[i + 1, j - 1]);
                        sum = sum + arr[i + 1, j - 1];
                    }
                    if(i+1 < rows && j+1 < cols)
                    {
                        Console.WriteLine(arr[i + 1, j + 1]);
                        sum = sum + arr[i + 1, j + 1];
                    }
            
            Console.WriteLine("Sum :" +sum);
            
        }
    }
}
