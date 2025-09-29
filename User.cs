using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuizNamespace
{
    class User
    {
        public string Login { get; set; }
        public string? Password { get; set; }
        public DateTime BirthDate { get; set; }
        public Dictionary<string, List<int>> Results { get; set; } = [];
        //Смена настроек
        public void ChangeSettings()
        {
            Console.Clear();
            while(true)
            {
                Console.WriteLine("Что вы хотите изменить?");
                Console.WriteLine("1 - Пароль.");
                Console.WriteLine("2 - Дату рождения.");
                Console.WriteLine("3 - Вернуться.");
                Console.WriteLine("0 - Выход.");
                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    Console.Clear();
                    continue;
                }
                Console.Clear();
                switch (choice)
                {
                    case 0:
                        {
                            Environment.Exit(0);
                            break;
                        }
                    case 1:
                        {
                            Console.WriteLine("Введите старый пароль.");
                            string oldPassword = Console.ReadLine();
                            if (oldPassword != Password)
                            {
                                Console.WriteLine("Неверный пароль. Нажмите Enter, чтобы продолжить.");
                                Console.ReadLine();
                                Console.Clear();
                                break;
                            }
                            else
                            {
                                Console.WriteLine("Введите новый пароль.");
                                string? newPassword = Console.ReadLine();
                                if (newPassword == Password)
                                {
                                    Console.WriteLine("Новый пароль не должен совпадать со старым.\n");
                                    break;
                                }
                                Password = newPassword;
                                Console.WriteLine("Пароль успешно изменен.");
                                Console.WriteLine("Нажмите Enter, чтобы продолжить.");
                                Console.ReadLine();
                                Console.Clear();
                            }
                            return;
                        }
                    case 2:
                        {
                            Console.WriteLine("Введите новую дату рождения в формате \"ГГГГ ММ ДД\" без кавычек.");
                            if (!DateTime.TryParse(Console.ReadLine(), out DateTime newBirthDate) || newBirthDate > DateTime.Now || newBirthDate.Year < 1900)
                            {
                                Console.WriteLine("Введена некорректная дата. Дата рождения не была изменена.\nНажмите Enter, чтобы продолжить.");
                                Console.ReadLine();
                                Console.Clear();
                                break;
                            }
                            else
                            {
                                BirthDate = newBirthDate;
                                Console.WriteLine("Дата рождения успешно изменена.");
                                Console.WriteLine("Нажмите Enter, чтобы продолжить.");
                                Console.ReadLine();
                                Console.Clear();
                            }
                            return;
                        }
                    case 3:
                        {
                            return;
                        }
                    default:
                        {
                            Console.WriteLine("Неверный выбор.");
                            Thread.Sleep(700);
                            break;
                        }

                }
            }
        }
        //Сохранение результатов викторины в личную статистику пользователя
        public void SaveResults(string discipline, int result)
        {
            if(Results == null)
                Results = new Dictionary<string, List<int>>();
            if (!Results.ContainsKey(discipline))
            {
                Results[discipline] = new List<int>();
            }
            Results[discipline].Add(result);
        }
        //Вывод статистики в консоль
        public void PrintResults()
        {
            Console.Clear();
            if (Results.Count == 0)
            {
                Console.WriteLine("У вас пока нет результатов.");
                return;
            }

            Console.WriteLine("Ваши результаты:");
            foreach (var discipline in Results)
            {
                Console.WriteLine($"Дисциплина: {discipline.Key}");
                Console.WriteLine("Результаты: " + string.Join(", ", discipline.Value));
                Console.WriteLine();
            }
        }
    }
}
