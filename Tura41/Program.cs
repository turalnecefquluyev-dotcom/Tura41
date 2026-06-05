//Tapşırıq 1
using System;

class Program
{
    static void Main()
    {

        Console.Write("1 ilə 100 arasında bir ədəd daxil edin: ");


        if (int.TryParse(Console.ReadLine(), out int ədəd))
        {

            if (ədəd >= 1 && ədəd <= 100)
            {

                if (ədəd % 3 == 0 && ədəd % 5 == 0)
                {
                    Console.WriteLine("FizzBuzz");
                }

                else if (ədəd % 3 == 0)
                {
                    Console.WriteLine("Fizz");
                }

                else if (ədəd % 5 == 0)
                {
                    Console.WriteLine("Buzz");
                }

                else
                {
                    Console.WriteLine(ədəd);
                }
            }
            else
            {
                Console.WriteLine(" 1 ilə 100 arasında bir ədəd daxil edin!");
            }
        }
        else
        {
            Console.WriteLine("Düzgün 1 ədəd daxil etmədiniz!");
        }



        //Tapşırıq 2



        Console.Write("Dəyəri daxil edin (məsələn, 90): ");
        double deyer = Convert.ToDouble(Console.ReadLine());


        Console.Write("Faizi daxil edin (məsələn, 10): ");
        double faiz = Convert.ToDouble(Console.ReadLine());


        double netice = (deyer * faiz) / 100;


        Console.WriteLine($"Nəticə: {deyer}-ın {faiz} faizi {netice}-dir.");









        //Tapşırıq 3
        Console.WriteLine("1. Fahrenheit-dən Selsiyə (F -> C)");
        Console.WriteLine("2. Selsidən Fahrenheit-ə (C -> F)");


        Console.Write("Seçiminizi daxil edin (1 və ya 2): ");
        string secim = Console.ReadLine();


        if (secim == "1")
        {
            Console.Write("Fahrenheit dərəcəsini daxil edin: ");
            if (double.TryParse(Console.ReadLine(), out double f))
            {
                double c = (f - 32) * 5 / 9;

                Console.WriteLine($"{f} Fahrenheit = {c:F2} Selsi");
            }
            else
            {
                Console.WriteLine("Xəta: Doğru bir ədəd daxil etmədiniz.");
            }
        }

        else if (secim == "2")
        {
            Console.Write("Selsi dərəcəsini daxil edin: ");
            if (double.TryParse(Console.ReadLine(), out double c))
            {
                double f = (c * 9 / 5) + 32;
                Console.WriteLine($"{c} Selsi = {f:F2} Fahrenheit");
            }
            else
            {
                Console.WriteLine("Xəta: Doğru bir ədəd daxil etmədiniz.");
            }
        }

        else
        {
            Console.WriteLine("Xəta: Yanlış seçim etdiniz. Zəhmət olmasa 1 və ya 2 daxil edin.");
        }
    }
}