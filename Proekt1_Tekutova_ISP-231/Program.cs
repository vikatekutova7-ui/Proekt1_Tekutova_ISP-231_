using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proekt1_Tekutova_ISP_231
{

    using System;
    class Program
    {
        static void Main() 
        {
            Game game = new Game();
            game.Start();
        }
    }
    class Game
    {
        private int score = 0;
        private bool history = false;
        private bool geography = false;
        private bool science = false;

        public void Start()
        {
            Console.WriteLine("=== ВИКТОРИНА ===");

            while (true)
            {
                Console.WriteLine("\nВыберите категорию:");
                Console.WriteLine("1 - История" );
                Console.WriteLine("2 - География" );
                Console.WriteLine("3 - Наука");
                Console.WriteLine("0 - Выход");
                if (history && geography && science)
                {
                    Console.WriteLine("\n ПОЗДРАВЛЯЕМ! Вы прошли все категории!");
                    Console.WriteLine($"Ваши баллы: {score} баллов");
                    return;
                }
                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        if (!history)
                        {
                            StartHistoryQuiz();
                            history = true;
                        }
                        else
                        {
                            Console.WriteLine("Вы уже прошли эту категорию!");
                        }
                        break;
                    case "2":
                        if (!geography)
                        {
                            StartGeographyQuiz();
                            geography = true;
                        }
                        else
                        {
                            Console.WriteLine("Вы уже прошли эту категорию!");
                        }
                        break;
                    case "3":
                        if (!science)
                        {
                            StartScienceQuiz();
                            science = true;
                        }
                        else
                        {
                            Console.WriteLine("Вы уже прошли эту категорию!");
                        }
                        break;
                    case "0":
                        Console.WriteLine($"\nИгра окончена! Итог: {score} баллов");
                        return;
                    default:
                        Console.WriteLine("Неверный выбор!");
                        break;
                }
            }
        }
        private void StartHistoryQuiz()
        {
            Console.WriteLine("\n=== ВИКТОРИНА ПО ИСТОРИИ ===");
            Console.WriteLine("\n1. В каком году началась Вторая мировая война?");
            Console.WriteLine("а) 1939");
            Console.WriteLine("б) 1941");
            Console.WriteLine("в) 1937");
            Console.Write("Ваш ответ: ");
            string answer = Console.ReadLine();
            if (answer?.ToLower() == "а")
            {
                Console.WriteLine("Молодечик! +1 балл");
                score++;
            }
            else
            {
                Console.WriteLine("Неправильно! Правильный ответ: а) 1939");
            }
            Console.WriteLine("\n2. Кто был первым президентом России?");
            Console.WriteLine("а) В.В. Путин ");
            Console.WriteLine("б) Б.Н. Ельцин");
            Console.WriteLine("в) Д.А. Медведев");
            Console.Write("Ваш ответ: ");
            answer = Console.ReadLine();
            if (answer?.ToLower() == "б")
            {
                Console.WriteLine("Молодечик! +1 балл");
                score++;
            }
            else
            {
                Console.WriteLine("Неправильно! Правильный ответ: б) Б.Н. Ельцин");
            }
            Console.WriteLine($"\nКатегория <<История>> завершена! Ваши баллы: {score}");
        }
        private void StartGeographyQuiz()
        {
            Console.WriteLine("\n=== ВИКТОРИНА ПО ГЕОГРАФИИ ===");
            Console.WriteLine("\n1. Какая самая длинная река в мире?");
            Console.WriteLine("а) Амазонка");
            Console.WriteLine("б) Нил");
            Console.WriteLine("в) Волга");
            Console.Write("Ваш ответ: ");
            string answer = Console.ReadLine();
            if (answer?.ToLower() == "а")
            {
                Console.WriteLine("Молодечик! +1 балл");
                score++;
            }
            else
            {
                Console.WriteLine("Неправильно! Правильный ответ: а) Амазонка");
            }
            Console.WriteLine("\n2. Какая страна имеет наибольшую площадь?");
            Console.WriteLine("а) Китай");
            Console.WriteLine("б) Канада");
            Console.WriteLine("в) Россия");
            Console.Write("Ваш ответ: ");
            answer = Console.ReadLine();
            if (answer?.ToLower() == "в")
            {
                Console.WriteLine("Молодечик! +1 балл");
                score++;
            }
            else
            {
                Console.WriteLine("Неправильно! Правильный ответ: в) Россия");
            }
            Console.WriteLine($"\nКатегория <<География>> завершена! Ваши баллы:: {score}");
        }
        private void StartScienceQuiz()
        {
            Console.WriteLine("\n=== ВИКТОРИНА ПО НАУКЕ ===");
            Console.WriteLine("\n1. Какова химическая формула воды?");
            Console.WriteLine("а) H2O");
            Console.WriteLine("б) O2");
            Console.WriteLine("в) NaCl");
            Console.Write("Ваш ответ: ");
            string answer = Console.ReadLine();
            if (answer?.ToLower() == "а")
            {
                Console.WriteLine("Молодечик! +1 балл");
                score++;
            }
            else
            {
                Console.WriteLine("Неправильно! Правильный ответ: а) H2O");
            }
            Console.WriteLine("\n2. Какая планета самая большая в Солнечной системе?");
            Console.WriteLine("а) Сатурн");
            Console.WriteLine("б) Юпитер");
            Console.WriteLine("в) Земля");
            Console.Write("Ваш ответ: ");
            answer = Console.ReadLine();
            if (answer?.ToLower() == "б")
            {
                Console.WriteLine("Молодечик! +1 балл");
                score++;
            }
            else
            {
                Console.WriteLine("Неправильно! Правильный ответ: б) Юпитер");
            }
            Console.WriteLine($"\nКатегория <<Наука>> завершена! Ваши баллы: {score}");
        }
    }
}