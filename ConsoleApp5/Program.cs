using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    internal class Program
    {
        public static int countLetters(List<string> list)
        {
            int count = 0;

            var options = new ParallelOptions
            {
                MaxDegreeOfParallelism = 3
            };

            Parallel.ForEach(list, options, item =>
            {
                Console.WriteLine($"[{DateTime.Now:mm:ss.fff}] Поток {Thread.CurrentThread.ManagedThreadId} обрабатывает: {item}");

                Interlocked.Add(ref count, item.Length);
            });



            return count;
        }
        static void Main(string[] args)
        {
            List<string> list = new List<string>();

            for (int i = 0; i < 1000; i++)
            {
                list.Add("0123456789");
            }

            Console.WriteLine(countLetters(list));


            Console.ReadLine();
        }
    }
}
