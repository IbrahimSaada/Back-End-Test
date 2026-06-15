using System;

namespace Back_End_Test
{
    public class Problem1
    {
        public static void Run()
        {
            int result = SmallestMultiple(22);
            Console.WriteLine(result);

            // test for n = 5    result = 60
            //(1,2) // 2
            //(2,3) // 2,4,6,8,10     3,6,9   6
            //(6,4) // 6,12,18,24  4,8,12,16    12
            //(12,5)//  12,24,48,60   5,10,15,20,25...60   60
        }

        public static int SmallestMultiple(int n)
        {
            if (n < 1)
            {
                throw new ArgumentException("n must be >= 1");
            }

            int result = 1;

            for (int i = 2; i <= n; i++)
            {
                result = LCM(result, i);
            }

            return result;
        }

        public static int GCD(int a, int b)
        {
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }

            return a;
        }

        public static int LCM(int a, int b)
        {
            return (a / GCD(a, b)) * b;
        }
    }
}