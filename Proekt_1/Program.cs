using System;
using System.Collections.Generic;

namespace Proekt_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Битва рыцаря с монстрами ===\n");

            var knight = new Knight("Елисей Цукини");
            var monsters = new List<Monster>
        {
            new Monster("Гоблин"),
            new Monster("Тролль")
        };

            foreach (var monster in monsters)
            {
                Console.WriteLine($"\n-- Новый враг: {monster.Name}! --");

                while (knight.IsAlive && monster.IsAlive)
                {
                    Console.WriteLine("\nВыберите действие:");
                    Console.WriteLine("1. Атаковать");
                    Console.WriteLine("2. Использовать зелье");
                    Console.Write("Ваш выбор: ");

                    string input = Console.ReadLine();
                    Console.WriteLine();

                    if (input == "1")
                        knight.Attack(monster);
                    else if (input == "2")
                        knight.UsePotion();
                    else
                        Console.WriteLine("Неверный ввод — пропуск хода!");

                    if (monster.IsAlive)
                        monster.Attack(knight);

                    if (!knight.IsAlive)
                    {
                        Console.WriteLine("\nРыцарь пал в бою... Игра окончена.");
                        return;
                    }

                    if (!monster.IsAlive)
                        Console.WriteLine($"{monster.Name} повержен!");
                }
            }

            Console.WriteLine("\nПоздравляем! Все враги убиты. Рыцарь победил!");
        }
    }
}