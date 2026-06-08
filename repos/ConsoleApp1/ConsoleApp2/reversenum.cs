using System;

namespace ConsoleApp2
{
    internal class Reversenum
    {
        public static void Run()
        {
            int num = 1234;
            int reverse = 0;

            while (num > 0)
            {
                int rem = num % 10;
                reverse = reverse * 10 + rem;
                num = num / 10;
            }

            Console.WriteLine(reverse);
        }
    }
}
