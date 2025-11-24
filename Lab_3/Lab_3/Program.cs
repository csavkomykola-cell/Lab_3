using System;
using System.Text;


struct Car
{
    public string Name;
    public double Price;
    public int Quantity;
    public string Category;
    public Car(string name, double price, int quantity, string category)
    {
        Name = name;
        Price = price;
        Quantity = quantity;
        Category = category;
    }
}
partial class Program
{
    static Car[] cars = new Car[5]
    {
        new Car("Кросовер", 850000, 0, "Позашляховик"),
        new Car("Купе", 1200000, 0, "Спортивне"),
        new Car("Седан", 700000, 0, "Комфорт"),
        new Car("Універсал", 950000, 0, "Сімейне"),
        new Car("Хетчбек", 600000, 0, "Міське")
    };
    static void Main()
    {
        Console.Title = "Автосалон — Лабораторна №2";
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;
        Login();
        MainMenu();
    }
    static void Login()
    {
        string login, pass;
        int attempts = 3;
        do
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n=== ВХІД У СИСТЕМУ ===");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("(логін: admin, пароль: 4444)");
            Console.ResetColor();
            Console.Write("Логін: "); login = Console.ReadLine();
            Console.Write("Пароль: "); pass = Console.ReadLine();
            if (login == "admin" && pass == "4444")
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Вхід виконано");
                Console.ResetColor();
                break;
            }
            attempts--;
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Невірні дані. Залишилось спроб: {attempts}");
            Console.ResetColor();
            if (attempts == 0) Environment.Exit(0);
        } while (true);
    }
    static void MainMenu()
    {
        while (true)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n=== ГОЛОВНЕ МЕНЮ ===");
            Console.ResetColor();
            Console.WriteLine("1. Ввести кількість авто");
            Console.WriteLine("2. Показати автомобілі");
            Console.WriteLine("3. Інформація про автосалон");
            Console.WriteLine("4. Налаштування");
            Console.WriteLine("5. Статистика");
            Console.WriteLine("6. Звіт");
            Console.WriteLine("0. Вихід");
            Console.Write("Ваш вибір: ");
            int choice;
            try
            {
                choice = int.Parse(Console.ReadLine());
            }
            catch (FormatException)
            {
                Console.WriteLine("Помилка: введiть число!");
                continue;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Непередбачена помилка: {ex.Message}");
                continue;
            }
            switch (choice)
            {
                case 1: InputCars(); break;
                case 2: ShowCars(); break;
                case 3: ShowInfo(); break;
                case 4: Settings(); break;
                case 5: ShowStats(); break;
                case 6: CreateReport(); break;
                case 0: return;
                default: Console.WriteLine("Невірний вибір"); break;
            }
        }
    }
    static void InputCars()
    {
        Console.WriteLine("\n=== Введення кількості авто ===");
        for (int i = 0; i < cars.Length; i++)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\nАвто #{i + 1} ({cars[i].Name})");
            Console.ResetColor();
            int qty;
            while (true)
            {
                Console.Write("Кількість: ");
                if (int.TryParse(Console.ReadLine(), out qty) && qty >= 0)
                {
                    cars[i].Quantity = qty;
                    break;
                }
                Console.WriteLine("Введіть число більше 0");
            }
        }
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("\nКількість авто оновлено");
        Console.ResetColor();
    }
    static void ShowCars()
    {
        Console.WriteLine("\n=== СПИСОК АВТО ===");
        for (int i = 0; i < cars.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {cars[i].Name} | {cars[i].Price} грн | кільк.: {cars[i].Quantity} | {cars[i].Category}");
        }
    }
    static void ShowInfo()
    {
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine("AutoGalaxy — ваш надiйний партнер у свiтi авто!");
        Console.WriteLine("Ми пропонуємо якiснi автомобiлi з гарантiєю та знижками.");
        Console.WriteLine("Адреса: м. Ужгород, вул. Автомобiльна, 4");
        Console.ResetColor();
    }
    static void Settings()
    {
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.WriteLine("Функцiя в розробцi...");
        Console.ResetColor();
    }
    static void ShowStats()
    {
        double total = 0, sum = 0;
        int count = 0, expensive = 0;
        double min = double.MaxValue, max = double.MinValue;
        string minName = "", maxName = "";
        for (int i = 0; i < cars.Length; i++)
        {
            if (cars[i].Quantity <= 0) continue;
            total += cars[i].Price * cars[i].Quantity;
            sum += cars[i].Price;
            count++;
            if (cars[i].Price < min) { min = cars[i].Price; minName = cars[i].Name; }
            if (cars[i].Price > max) { max = cars[i].Price; maxName = cars[i].Name; }
            if (cars[i].Price > 900000) expensive++;
        }
        Console.WriteLine($"\nЗагальна вартість: {total} грн");
        Console.WriteLine($"Середня ціна: {(count > 0 ? Math.Round(sum / count, 2) : 0)} грн");
        Console.WriteLine($"Найдешевше авто: {minName} — {min} грн");
        Console.WriteLine($"Найдорожче авто: {maxName} — {max} грн");
        Console.WriteLine($"Авто дорожче 900000 грн: {expensive}");
    }
    static void CreateReport()
    {
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine("\n=== ЗВІТ ===\n");
        Console.ResetColor();
        ShowCars();
        double total = 0;
        for (int i = 0; i < cars.Length; i++)
        {
            total += cars[i].Price * cars[i].Quantity;
        }
        Random rnd = new Random();
        double discountPercent = rnd.Next(5, 11);
        double discount = total * discountPercent / 100;
        double toPay = total - discount;
        total = Math.Round(total, 2);
        discount = Math.Round(discount, 2);
        toPay = Math.Round(toPay, 2);
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("\nРозрахунок вартості:");
        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine($"Загальна сума: {total} грн");
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"Знижка ({discountPercent}%): -{discount} грн");
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"До сплати: {toPay} грн");
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("===============================\n");
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine("Дякуємо за покупку!");
        Console.ResetColor();
    }
}