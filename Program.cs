using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static task3.Program;

namespace task3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a = int.Parse(Console.ReadLine());
            int b = int.Parse(Console.ReadLine());
            try
            {
                Console.WriteLine(a / b);
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("Division by zero is not allowed.");
            }
            finally {
                Console.WriteLine("Execution completed.");
            }
            //question two
            try
            {
                Console.WriteLine("enter a number which you have to find in array");
                int x = Convert.ToInt32(Console.ReadLine());
                int[] arr = new int[1];
                Console.WriteLine("enter number for array");
                for (int i = 0; i < arr.Length; i++)
                {
                    arr[i] = Convert.ToInt32(Console.ReadLine());
                }
                Console.WriteLine(arr[x]);
            }
            catch (IndexOutOfRangeException e)
            {
                Console.WriteLine(e.Message);
            }
            catch (FormatException e)
            {
                Console.WriteLine(e.Message);
            }
            catch (OverflowException e)
            {
                Console.WriteLine(e.Message);
            }

            //question3
            try
            {
                Console.WriteLine("enter your salary");
                int sal = int.Parse(Console.ReadLine());
                if(sal < 0)
                {
                    throw new NegativeSalaryException("Salary should be greater than 0");
                }
                Console.WriteLine("Salary is :" +sal);
            }
            catch(NegativeSalaryException e)
            {
                Console.WriteLine(e.Message);
            }

            //question 4
            try
            {
                Console.WriteLine("enter amnt");
                
                double Amount = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine("enter withdrawal");
                double with = Convert.ToDouble(Console.ReadLine());
                double rem = Amount - with;
                if (rem < 0)
                {
                    throw new NegativeSalaryException("you have Insufficient balance");
                }
                else
                {
                    Console.WriteLine("your remaning balnace is :" + rem);
                }
            }
            catch (NegativeSalaryException e) {
                Console.WriteLine(e.Message); 
            }

            // qouestion 5
            try
            {
                Console.WriteLine("enter marks to store in array");
                int[] mark = new int[3];
                for (int i = 0; i < mark.Length; i++)
                {
                    mark[i] = int.Parse(Console.ReadLine());
                    if (mark[i] <= 0 || mark[i] >= 100)
                    {
                        throw new InvalidMarksException("marks should contains between 0 to 100");
                    }
                }
                Console.WriteLine("record store successfuly");
            }
            catch(InvalidMarksException e)
            {
                Console.WriteLine(e.Message);
            }
            
            

            

        }

        public class NegativeSalaryException :Exception
        {
            public NegativeSalaryException(String message) : base(message) { }
        }
        public class InvalidMarksException  : Exception
        {
            public InvalidMarksException(String message) : base(message) { }
        }

    }
}
