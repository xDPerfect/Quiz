using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using System.Threading.Tasks;

namespace QuizNamespace
{
    class TopResultManager
    {
        //Вывод топ20 по конкретной викторине
        public static void ShowTop20(string topResultsPath)
        {
            Console.Clear();
            string? discipline = ChooseDisciplineForTop();
            if (discipline == null) return;

            DisplayTopResults(topResultsPath, discipline);
        }
        //Выбор дисциплины для отображения
        private static string? ChooseDisciplineForTop()
        {
            Console.WriteLine("Выберите дисциплину для просмотра топа:");
            Console.WriteLine("1 - История.");
            Console.WriteLine("2 - География.");
            Console.WriteLine("3 - Биология.");
            Console.WriteLine("4 - Математика.");
            Console.WriteLine("5 - Литература.");
            Console.WriteLine("6 - Смешанная.");

            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                return null;
            }

            switch (choice)
            {
                case 1:
                    {
                        return "История";
                    }
                case 2:
                    {
                        return "География";
                    }
                case 3:
                    {
                        return "Биология";
                    }
                case 4:
                    {
                        return "Математика";
                    }
                case 5:
                    {
                        return "Литература";
                    }
                case 6:
                    {
                        return "Смешанная";
                    }
                default:
                    {
                        return null;
                    }
            }
        }
        //Запрос на вывод топ20
        private static void DisplayTopResults(string topResultsPath, string discipline)
        {
            if (!File.Exists(topResultsPath))
            {
                Console.WriteLine("Результатов нет.");
                return;
            }

            try
            {
                string jsonTopResults = File.ReadAllText(topResultsPath);
                var allResults = JsonSerializer.Deserialize<List<TopResult>>(jsonTopResults) ?? [];
                var top20 = allResults
                    .Where(r => r.Discipline == discipline)
                    .OrderByDescending(r => r.Score)
                    .ThenBy(r => r.Date)
                    .Take(20)
                    .ToList();

                Console.Clear();
                Console.WriteLine($"Топ-20 по дисциплине: {discipline}");

                if (top20.Count == 0)
                    Console.WriteLine("Нет результатов.");
                else
                {
                    for (int i = 0; i < top20.Count; i++)
                    {
                        Console.WriteLine($"{i + 1}. {top20[i].UserLogin} - {top20[i].Score} баллов ({top20[i].Date:dd.MM.yyyy HH:mm})");
                    }
                }
            }
            catch (Exception)
            {
                Console.WriteLine("Ошибка загрузки.");
            }
        }
    }
}
