using QuizNamespace;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;

string UserPath = "Users.json";
string TopResultsPath = "TopResults.json";
var Options = new JsonSerializerOptions { WriteIndented = true, Encoder = JavaScriptEncoder.Create(UnicodeRanges.Cyrillic, UnicodeRanges.BasicLatin) };

List<User> Users = [];
User CurrentUser = new();
UserManager UserManager = new(UserPath, Options);
QuizManager QuizManager = new();

//Непустой ввод (для логина)
string GetNonEmptyInput(string str)
{
    string? input;
    do
    {
        Console.WriteLine(str);
        input = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(input))
            Console.WriteLine("Поле не может быть пустым.");
    } while (string.IsNullOrWhiteSpace(input));
    return input;
}
//Дата рождения
DateTime GetBirthDate()
{
    while (true)
    {
        Console.WriteLine("Введите дату рождения в формате \"ГГГГ ММ ДД\" без кавычек.");
        if (DateTime.TryParse(Console.ReadLine(), out DateTime birthDate) &&
            birthDate <= DateTime.Now && birthDate.Year >= 1900)
        {
            return birthDate;
        }
        Console.WriteLine("Некорректная дата. Попробуйте еще раз.");
    }
}
//Процесс входа в учетную запись
void Login()
{
    Console.Clear();
    string login = GetNonEmptyInput("Введите логин.");
    Console.WriteLine("Введите пароль.");
    string? password = Console.ReadLine();

    if (UserManager.LogInUser(login, password, Users, out CurrentUser))
    {
        Menu();
    }
    else
    {
        Console.WriteLine("Неверный логин или пароль. Нажмите Enter, чтобы продолжить.");
        Console.ReadLine();
    }
}
//Процесс регистрации учетной записи
void Registration()
{
    Console.Clear();
    string login = GetNonEmptyInput("Введите логин.");

    if (Users.Any(u => u.Login == login))
    {
        Console.WriteLine("Пользователь с таким именем уже существует. Нажмите Enter, чтобы продолжить.");
        Console.ReadLine();
        return;
    }

    Console.WriteLine("Введите пароль.");
    string? password = Console.ReadLine();
    DateTime birthDate = GetBirthDate();

    if (UserManager.RegisterUser(login, password, birthDate, Users))
    {
        Console.WriteLine("Регистрация успешна! Нажмите Enter для продолжения...");
        Console.ReadLine();
    }
}
//Стартовое меню входа
void StartMenu()
{
    while(true)
    {
        Console.Clear();
        Console.WriteLine("Выберите действие.");
        Console.WriteLine("1 - Войти.");
        Console.WriteLine("2 - Зарегистрироваться.");
        Console.WriteLine("0 - Выход.");
        if (!int.TryParse(Console.ReadLine(), out int choice))
        {
            continue;
        }
        switch(choice)
        {
            case 1:
            {
                Login();
                break;
            }
            case 2:
            {
                Registration();
                break;
            }
            case 0:
            {
                Environment.Exit(0);
                break;
            }
            default:
            {
                Console.WriteLine("Неверный выбор.\n");
                Thread.Sleep(700);
                break;
            }
        }
    }
}
//Основное меню программы
void Menu()
{    
    while(true)
    {
        Console.Clear();
        Console.WriteLine("Выберите действие.");
        Console.WriteLine("1 - Начать новую викторину.");
        Console.WriteLine("2 - Посмотреть результаты своих прошлых викторин.");
        Console.WriteLine("3 - Посмотреть топ-20 по конкретной викторине.");
        Console.WriteLine("4 - Изменить настройки.");
        Console.WriteLine("5 - Выйти из аккаунта.");
        Console.WriteLine("0 - Выход.");
        if (!int.TryParse(Console.ReadLine(), out int choice))
        {
            continue;
        }
        switch (choice)
        {
            case 1:
                {
                    Console.Clear();
                    QuizManager.StartQuiz(CurrentUser, Users, UserPath, Options);                    
                    break;
                }
            case 2:
                {
                    CurrentUser.PrintResults();
                    Console.WriteLine("Нажмите Enter, чтобы продолжить.");
                    Console.ReadLine();
                    break;
                }
            case 3:
                {
                    TopResultManager.ShowTop20(TopResultsPath);
                    Console.WriteLine("Нажмите Enter, чтобы продолжить.");
                    Console.ReadLine();
                    break;
                }
            case 4:
                {
                    CurrentUser.ChangeSettings();
                    UserManager.SaveUsers(Users);
                    break;
                }
            case 5:
                {
                    return;
                }
            case 0:
                {
                    Environment.Exit(0);
                    break;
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
//Предварительная загрузка пользователей из файла и запуск
Users = UserManager.LoadUsers();
StartMenu();