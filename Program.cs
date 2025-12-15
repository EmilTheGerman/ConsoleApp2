using System;

class Program
{
    static string[] names = { "Гiтара", "Скрипка", "Фортепiано", "Барабани", "Саксофон" };
    static decimal[] prices = { 12000m, 15000m, 40000m, 18000m, 25000m };

    static void Main()
    {
        while (true)
        {
            ShowMenu();
            Console.Write("Ваш вибiр: ");

            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("Помилка! Введiть число.");
                continue;
            }

            switch (choice)
            {
                case 1:
                    ShowProducts();
                    break;
                case 2:
                    CalculatePurchase();
                    break;
                case 3:
                    ShowInfo();
                    break;
                case 4:
                    SettingsStub();
                    break;
                case 0:
                    Console.WriteLine("Роботу програми завершено.");
                    return;
                default:
                    Console.WriteLine("Невiрний пункт меню.");
                    break;
            }

            Console.WriteLine("\nНатиснiть Enter для продовження...");
            Console.ReadLine();
            Console.Clear();
        }
    }

    static void ShowMenu()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("=== Магазин музичних iнструментiв ===");
        Console.ResetColor();
        Console.WriteLine("1. Перегляд товарiв");
        Console.WriteLine("2. Розрахунок покупки");
        Console.WriteLine("3. iнформацiя про магазин");
        Console.WriteLine("4. Налаштування");
        Console.WriteLine("0. Вихiд");
        Console.WriteLine();
    }

    static void ShowProducts()
    {
        Console.WriteLine("Список товарiв:");
        for (int i = 0; i < names.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {names[i]} — {prices[i]} грн");
        }
    }

    static void CalculatePurchase()
    {
        decimal total = 0m;

        while (true)
        {
            ShowProducts();
            Console.Write("Оберiть товар (0 — завершити): ");

            if (!int.TryParse(Console.ReadLine(), out int choice) || choice < 0 || choice > names.Length)
            {
                Console.WriteLine("Невiрний вибiр.");
                continue;
            }

            if (choice == 0)
                break;

            Console.Write("Кiлькiсть: ");
            if (!int.TryParse(Console.ReadLine(), out int qty) || qty <= 0)
            {
                Console.WriteLine("Невiрна кiлькiсть.");
                continue;
            }

            total += prices[choice - 1] * qty;
        }

        Random rnd = new Random();
        decimal discountPercent = rnd.Next(0, 11);
        decimal discountValue = total * discountPercent / 100m;
        decimal finalPrice = total - discountValue;

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"Сума без знижки: {total} грн");
        Console.WriteLine($"Знижка: {discountPercent}% = {discountValue} грн");
        Console.WriteLine($"До оплати: {finalPrice} грн");
        Console.ResetColor();
    }

    static void ShowInfo()
    {
        Console.WriteLine("Магазин музичних iнструментiв");
        Console.WriteLine("Працюємо з 2024 року");
        Console.WriteLine("Телефон: +38 (000) 123-45-67");
    }

    static void SettingsStub()
    {
        Console.WriteLine("Функцiя в розробцi.");
    }
}
