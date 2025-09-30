// ЗАДАНИЕ 1
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Программа-календарь для месяца мая ===");

        // Input starting day of the week
        int startDayOfWeek;
        do
        {
            Console.Write("Введите номер дня недели, с которого начинается месяц (1-пн, 2-вт, 3-ср, 4-чт, 5-пт, 6-сб, 7-вс): ");
        } while (!int.TryParse(Console.ReadLine(), out startDayOfWeek) || startDayOfWeek < 1 || startDayOfWeek > 7);

        // Input day of the month
        int dayOfMonth;
        do
        {
            Console.Write("Введите день месяца (1-31): ");
        } while (!int.TryParse(Console.ReadLine(), out dayOfMonth) || dayOfMonth < 1 || dayOfMonth > 31);

        // Calculate day of the week for the given date
        int currentDayOfWeek = (startDayOfWeek + dayOfMonth - 2) % 7 + 1;

        // Check if it's a weekend
        bool isWeekend = currentDayOfWeek == 6 || currentDayOfWeek == 7; // Saturday or Sunday
        bool isHoliday = (dayOfMonth >= 1 && dayOfMonth <= 5) || (dayOfMonth >= 8 && dayOfMonth <= 10); // May holidays

        Console.WriteLine("--- Проверяем выходной ли день ---");

        if (isWeekend || isHoliday)
        {
            Console.WriteLine("Выходной день");
        }
        else
        {
            Console.WriteLine("Рабочий день");
        }
    }
}

// ЗАДАНИЕ 2

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Программа для банкомата ===");

        // Input amount
        int amount;
        do
        {
            Console.Write("Введите сумму для снятия (кратную 100): ");
        } while (!int.TryParse(Console.ReadLine(), out amount) || amount <= 0);

        // Check constraints
        if (amount > 150000)
        {
            Console.WriteLine("Ошибка: Банкомат не может выдать более 150 000 рублей за один раз.");
            return;
        }

        if (amount % 100 != 0)
        {
            Console.WriteLine("Ошибка: Невозможно выдать точную сумму. Сумма должна быть кратной 100.");
            return;
        }

        // Banknote denominations
        int[] denominations = { 5000, 2000, 1000, 500, 200, 100 };
        int[] count = new int[denominations.Length];

        int remainingAmount = amount;

        // Calculate number of banknotes for each denomination
        for (int i = 0; i < denominations.Length; i++)
        {
            count[i] = remainingAmount / denominations[i];
            remainingAmount %= denominations[i];
        }

        // Check if exact amount can be issued
        if (remainingAmount != 0)
        {
            Console.WriteLine("Невозможно выдать точную сумму данным набором купюр.");
            return;
        }

        // Display results
        Console.WriteLine($"Сумма: {amount} рублей");
        Console.WriteLine("Купюры для выдачи:");

        bool hasBanknotes = false;
        for (int i = 0; i < denominations.Length; i++)
        {
            if (count[i] > 0)
            {
                Console.WriteLine($"{count[i]} по {denominations[i]} рублей");
                hasBanknotes = true;
            }
        }

        if (!hasBanknotes)
        {
            Console.WriteLine("Нет подходящих купюр для выдачи.");
        }
    }
}