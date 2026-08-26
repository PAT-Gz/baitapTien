using System;

namespace Tienbaitap
{
    internal class Btap3
    {
        public static bool IsPrime(int n)
        {
            if (n < 2)
            {
                return false;
            }

            for (int i = 2; i <= Math.Sqrt(n); i++)
            {
                if (n % i == 0)
                {
                    return false;
                }
            }

            return true;
        }

        public static bool IsPerfectNumber(int n)
        {
            if (n <= 1)
            {
                return false;
            }

            int sum = 1;

            for (int i = 2; i <= n / 2; i++)
            {
                if (n % i == 0)
                {
                    sum += i;
                }
            }

            return sum == n;
        }

        public static void Run()
        {
            Console.Write("Nhap so nguyen duong N: ");
            int n = int.Parse(Console.ReadLine());

            if (IsPrime(n))
            {
                Console.WriteLine($"{n} la So nguyen to!");
            }
            else
            {
                Console.WriteLine($"{n} KHONG la So nguyen to.");
            }

            if (IsPerfectNumber(n))
            {
                Console.WriteLine($"{n} la So hoan hao!");
            }
            else
            {
                Console.WriteLine($"{n} KHONG la So hoan hao.");
            }

            Console.Write($"Day Fibonacci {n} so: ");

            int f1 = 0;
            int f2 = 1;

            for (int i = 0; i < n; i++)
            {
                Console.Write(f1);

                if (i < n - 1)
                {
                    Console.Write(", ");
                }

                int next = f1 + f2;
                f1 = f2;
                f2 = next;
            }

            Console.WriteLine();
        }
    }
}