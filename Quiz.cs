using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace QuizNamespace
{
    class Quiz
    {
        public User User { get; set; }
        public string Discipline { get; set; }
        public List<Question> Questions { get; set; }     
        
        //Загрузка вопросов из файла для конкретной викторины
        public void LoadQuestions(string filename)
        {
            if (!File.Exists(filename))
            {
                Console.WriteLine("Ошибка открытия файла.");
                return;
            }            
            string json = File.ReadAllText(filename);
            if (string.IsNullOrWhiteSpace(json))
            {
                Console.WriteLine("Файл пустой.");
                Questions = [];
                return;
            }
            Questions = JsonSerializer.Deserialize<List<Question>>(json) ?? [];
            
        }
        //Загрузка вопросов из всех файлов для смешанной викторины и случайный выбор 20ти из них
        public void LoadAll()
        {
            string[] filepaths = { "History.json", "Geography.json", "Biology.json", "Math.json", "Literature.json" };         
            foreach (string filepath in filepaths)
            {
                if (!File.Exists(filepath))
                {
                    Console.WriteLine($"Ошибка открытия файла {filepath}.");
                    return;
                }    
            }
            Questions = [];
            List<Question> AllQuestions = [];
            foreach (string filepath in filepaths)
            {
                try
                {
                    string json = File.ReadAllText(filepath);
                    var questionsFromFile = JsonSerializer.Deserialize<List<Question>>(json);
                    if(questionsFromFile != null)
                        AllQuestions.AddRange(questionsFromFile);                 
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка при обработке {filepath}: {ex.Message}");
                }
            }
            if (AllQuestions.Count < 20)
            {
                Console.WriteLine("Недостаточно вопросов для составления викторины.");
                Questions = [];
                return;
            }
            Random random = new();
            for (int i = 0; i < 20; i++)
            {
                int index = random.Next(AllQuestions.Count);
                Questions.Add(AllQuestions[index]);
                AllQuestions.RemoveAt(index);
            }            
        }
        //Процесс самой викторины
        public int PlayQuiz()
        {
            int CorrectAnswersCount = 0;
            if (Questions == null || Questions.Count == 0)
            {
                Console.WriteLine("Ошибка: вопросы не загружены!");
                return -1;
            }
            try
            {
                foreach (Question question in Questions)
                {
                    Console.Clear();
                    Console.WriteLine(question);
                    if (!(int.TryParse(Console.ReadLine(), out int Answer)))
                        Answer = -1;
                    if (Answer - 1 == question.CorrectAnswerIndex)
                        CorrectAnswersCount++;
                }
                SaveResultToTop(User.Login, CorrectAnswersCount);
                Console.WriteLine($"Правильных ответов: {CorrectAnswersCount}.");
                return CorrectAnswersCount;
            }
            catch(Exception ex)
            {
                Console.WriteLine($"Ошибка во время прохождения викторины: {ex.Message}");
                return -1; 
            }
        }
        //Сохранение результатов в топ20
        public void SaveResultToTop(string userLogin, int score)
        {
            string topResultsPath = "TopResults.json";
            List<TopResult> topResults = [];

            if (File.Exists(topResultsPath))
            {
                string json = File.ReadAllText(topResultsPath);
                topResults = JsonSerializer.Deserialize<List<TopResult>>(json) ?? [];
            }

            var disciplineResults = topResults.Where(r => r.Discipline == Discipline).ToList();
            if (disciplineResults.Count >= 20)
            {
                int minScore = disciplineResults.Min(r => r.Score);
                if (score < minScore)
                {
                    return;
                }
            }

            topResults.Add(new TopResult
            {
                Discipline = Discipline,
                UserLogin = userLogin,
                Score = score,
                Date = DateTime.Now
            }
            );

            var filtered = topResults
                .GroupBy(t => t.Discipline)
                .SelectMany(g => g.OrderByDescending(t => t.Score).ThenBy(t => t.Date).Take(20))
                .ToList();

            var options = new JsonSerializerOptions { WriteIndented = true, Encoder = JavaScriptEncoder.Create(UnicodeRanges.Cyrillic, UnicodeRanges.BasicLatin) };
            string updatedJson = JsonSerializer.Serialize(filtered, options);
            File.WriteAllText(topResultsPath, updatedJson);
        }
    }
}
