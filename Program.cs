using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Course20_WhatIsThreadClass
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Thread t = new Thread(Method1);
            t.Start();

            Thread t2 = new Thread(Method2);
            t2.Start();

            //t.Join();
            //t2.Join();


            for (int i = 0; i < 20; i++)
            {
                Console.WriteLine("Main Thread: {0}", i);
                Thread.Sleep(500);
            }

        }

        public static void Method1()
        {
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine("Method1 Thread: {0}", i);
                Thread.Sleep(500);
            }
        }

        public static void Method2()
        {
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine("Method2 Thread: {0}", i);
                Thread.Sleep(500);
            }
        }
    }
}
