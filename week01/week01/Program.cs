using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace week01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("number\tsqure\tcube");
            //for (int i = 0; i <= 10; i++)
            //{
            //    Console.WriteLine($"{i,6} {i * i,7} {i * i * i,5}");
            //}
            


            Random random = new Random();
            int randomNumber = random.Next(); 
            int a = random.Next(5); 
            int b = random.Next(5); 
            Console.WriteLine($"what is {a}+{b} ?");
            while (true)
            {
                int answer = Convert.ToInt32(Console.ReadLine());
                if (answer == a + b)
                {
                    Console.WriteLine("correct");
                    break;
                }
                else
                {
                    Console.WriteLine("wrong answer, choose y/n");
                }
                if (Console.ReadLine()=="y")
                {
                    Console.WriteLine($"what is {a}+{b} ?");
                }
                else
                {
                    break;
                }
            }
          
        }
    }
}
