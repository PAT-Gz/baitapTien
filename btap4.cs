using System;

namespace Tienbaitap
{
    internal class Btap4
    {
        public static void Run()
        {
            int choice;

            do
            {
                Console.Clear();

                Console.WriteLine("========== MENU ==========");
                Console.WriteLine("1. Chay Bai tap 3.1 - Calculator");
                Console.WriteLine("2. Chay Bai tap 3.2 - Phuong trinh bac 2");
                Console.WriteLine("3. Chay Bai tap 3.3 - So nguyen to & Fibonacci");
                Console.WriteLine("0. Thoat");
                Console.WriteLine("==========================");

                Console.Write("Nhap lua chon: ");
                choice = int.Parse(Console.ReadLine());

                Console.Clear();

                switch (choice)
                {
                    case 1:
                        Btap1.Run();
                        break;

                    case 2:
                        Btap2.Run();
                        break;

                    case 3:
                        Btap3.Run();
                        break;

                    case 0:
                        Console.WriteLine("Da thoat chuong trinh.");
                        break;

                    default:
                        Console.WriteLine("Lua chon khong hop le!");
                        break;
                }

                if (choice != 0)
                {
                    Console.WriteLine();
                    Console.WriteLine("Nhan phim bat ky de quay lai Menu...");
                    Console.ReadKey();
                }

            } while (choice != 0);
        }
    }
}