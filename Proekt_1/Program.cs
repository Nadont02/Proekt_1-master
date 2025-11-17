using System;

namespace Proekt_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random rand = new Random();
            int chislo = rand.Next(1, 101);

            int popitki = 0;
            bool ugadal = false;

            while (!ugadal)
            {
                Console.Write("Введи число от 1 до 100: ");
                string vvod = Console.ReadLine();

                try
                {
                    int otvet = Convert.ToInt32(vvod);
                    popitki++;

                    if (otvet == chislo)
                    {
                        ugadal = true;
                        Console.WriteLine($"Поздравляю! Ты угадал с {popitki} попытки!");
                    }
                    else if (otvet < chislo)
                    {
                        Console.WriteLine("Больше");
                    }
                    else
                    {
                        Console.WriteLine("Меньше");
                    }
                }
                catch
                {
                    Console.WriteLine("Введите целое число!");
                }
            }

            string ocenka;
            if (popitki == 1) ocenka = "ГЕНИЙ!";
            else if (popitki <= 3) ocenka = "Отлично!";
            else if (popitki <= 6) ocenka = "Хорошо!";
            else if (popitki <= 10) ocenka = "Неплохо!";
            else ocenka = "Попробуй ещё раз — будет лучше!";
            Console.WriteLine($"Твоя оценка: {ocenka}");
            Console.ReadLine(); 
        }
    }
}