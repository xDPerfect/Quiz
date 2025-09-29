using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace QuizNamespace
{
    class QuizManager
    {
        //Точка запуска викторины
        public void StartQuiz(User user, List<User> users, string userPath, JsonSerializerOptions options)
        {
            Console.Clear();
            ChooseDiscipline(user, users, userPath, options);
        }
        //Вывод правил
        private void PrintRules()
        {
            Console.WriteLine("Вам будет предложено 20 вопросов. Вы должны будете выбрать правильный вариант ответа и ввести его номер в консоль.");
            Console.WriteLine("Если вы введете что-то иное, этот ответ будет считаться неверным.\n");
        }
        //Выбор дисциплины и переход к викторине
        private void ChooseDiscipline(User user, List<User> users, string userPath, JsonSerializerOptions options)
        {
            while (true)
            {
                Console.Clear();
                PrintRules();
                Console.WriteLine("Выберите дисциплину.");
                Console.WriteLine("1 - История.");
                Console.WriteLine("2 - География.");
                Console.WriteLine("3 - Биология.");
                Console.WriteLine("4 - Математика.");
                Console.WriteLine("5 - Литература.");
                Console.WriteLine("6 - Смешанная.");
                Console.WriteLine("7 - Вернуться.");
                Console.WriteLine("0 - Выход.");

                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    continue;
                }

                string discipline = GetDisciplineByChoice(choice);
                if (discipline == "Вернуться") 
                    return;
                if (discipline == "Выход") 
                    Environment.Exit(0);
                if (discipline == "invalid")
                {
                    Console.WriteLine("Неверный выбор.");
                    Thread.Sleep(700);
                    continue;
                }
                PlayQuiz(user, discipline, users, userPath, options);
                Console.WriteLine("Нажмите Enter, чтобы продолжить.");
                Console.ReadLine();
            }
        }
        //Запрос дисциплины в виде строки (для загрузки вопросов из нужного файла)
        private string GetDisciplineByChoice(int choice)
        {
            switch(choice)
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
                case 7:
                    {
                        return "Вернуться";
                    }
                case 0:
                    {
                        return "Выход";
                    }
                default:
                    {
                        return "invalid";
                    }
            }
        }
        //Загрузка вопросов, прохождение викторины и сохранение результатов
        private void PlayQuiz(User user, string discipline, List<User> users, string userPath, JsonSerializerOptions options)
        {
            Quiz quiz = new()
            {
                User = user,
                Discipline = discipline
            };

            LoadQuestionsForQuiz(quiz, discipline);

            try
            {
                int score = quiz.PlayQuiz();
                if (score != -1)
                {
                    user.SaveResults(discipline, score);
                    SaveUsers(users, userPath, options);
                }
            }
            catch (Exception)
            {
                Console.WriteLine("Ошибка при выполнении викторины.");
            }
        }
        //Загрузка вопросов для дисциплины из соответствующего файла
        private void LoadQuestionsForQuiz(Quiz quiz, string discipline)
        {
            switch (discipline)
            {
                case "История":
                    {
                        quiz.LoadQuestions("History.json");
                        break;
                    }
                case "География":
                    {
                        quiz.LoadQuestions("Geography.json");
                        break;
                    }
                case "Биология":
                    {
                        quiz.LoadQuestions("Biology.json");
                        break;
                    }
                case "Математика":
                    {
                        quiz.LoadQuestions("Math.json");
                        break;
                    }
                case "Литература":
                    {
                        quiz.LoadQuestions("Literature.json");
                        break;
                    }
                case "Смешанная":
                    {
                        quiz.LoadAll();
                        break;
                    }
            }
        }
        //Запись данных о пользователе в файл (update)
        private void SaveUsers(List<User> users, string userPath, JsonSerializerOptions options)
        {
            try
            {
                string jsonUser = JsonSerializer.Serialize(users, options);
                File.WriteAllText(userPath, jsonUser);
            }
            catch (Exception)
            {
                Console.WriteLine("Ошибка сохранения результатов.");
            }
        }
    }
}
