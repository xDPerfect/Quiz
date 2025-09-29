using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace QuizNamespace
{
    class UserManager
    {
        private readonly string UserPath;
        private readonly JsonSerializerOptions Options;
        public UserManager(string path, JsonSerializerOptions options) 
        {
            UserPath = path;
            Options = options;
        }
        //Загрузка пользователей из файла
        public List<User> LoadUsers()
        {
            if (!File.Exists(UserPath))
                return [];

            try
            {
                string json = File.ReadAllText(UserPath);
                if (string.IsNullOrWhiteSpace(json))
                    return [];

                var result = JsonSerializer.Deserialize<List<User>>(json);
                return result ?? [];
            }
            catch (Exception)
            {
                Console.WriteLine($"Ошибка загрузки пользователей.");
                return [];
            }
        }
        //Сохранение пользователей в файл
        public bool SaveUsers(List<User> users)
        {
            try
            {
                string jsonUser = JsonSerializer.Serialize(users, Options);
                File.WriteAllText(UserPath, jsonUser);
                return true;
            }
            catch (Exception)
            {
                Console.WriteLine("Ошибка сохранения пользователей.");
                return false;
            }
        }
        //Проверка на успешный вход в учетную запись
        public bool LogInUser(string login, string? password, List<User> users, out User? user)
        {
            user = users.FirstOrDefault(u => u.Login == login && u.Password == password);
            return user != null;
        }
        //Регистрация и проверка на успешную запись в файл
        public bool RegisterUser(string login, string? password, DateTime birthDate, List<User> users)
        {
            users.Add(new User { Login = login, Password = password, BirthDate = birthDate });
            return SaveUsers(users);
        }
    }
}
