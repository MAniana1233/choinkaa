using System;
class Program
{
    static void Main()
    {
        Console.Write("Podaj liczbe poziomow (3-15): ");
        int n = int.Parse(Console.ReadLine());

        if (n < 3)
        {
            Console.WriteLine("Za mala choinka!");
        }
        else if (n > 15)
        {
            Console.WriteLine("Za duza choinka!");
        }
        else
        {
            for (int i = 1; i <= n; i++)
            {
                for (int j = 1; j <= n - i; j++)
                    Console.Write(" ");

                Console.Write("/");

                for (int j = 1; j <= 2 * i - 1; j++)
                    Console.Write("*");

                Console.WriteLine("\\");
            }

            int pien = 2;

            if (n >= 6 && n <= 9)
                pien = 3;
            else if (n >= 10)
                pien = 4;

            for (int i = 0; i < pien; i++)
            {
                for (int j = 1; j < n; j++)
                    Console.Write(" ");

                Console.WriteLine("||");
            }

            Console.Write("Ile prezentow chcesz? ");
            int prezenty = int.Parse(Console.ReadLine());

            for (int i = 0; i < prezenty; i++)
                Console.Write("[#] ");
        }
    }
}

