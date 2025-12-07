using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("Задание 1");
        string[] items = { "sword", "shield", "potion", "sword", "potion", "potion" };
        Console.Write("Массив предметов: ");
        Console.WriteLine(string.Join(", ", items));
        Console.WriteLine();

        Console.WriteLine("Задание 2");
        int[] scores = { 10, 20, 15, 30, 25 };
        int totalScore = 0;
        foreach (int score in scores)
        {
            totalScore += score;
        }
        Console.WriteLine($"Общее количество очков: {totalScore}");
        Console.WriteLine();

        Console.WriteLine("Задание 3");
        int[] numbers1 = { 1, 3, 7, 2, 5 };
        int max = numbers1[0];
        for (int i = 1; i < numbers1.Length; i++)
        {
            if (numbers1[i] > max)
                max = numbers1[i];
        }
        Console.WriteLine($"Максимальный элемент: {max}");
        Console.WriteLine();

        Console.WriteLine("Задание 4");
        int[] numbers2 = { 1, 2, 3, 4, 5 };
        int evenCount = 0, oddCount = 0;
        foreach (int num in numbers2)
        {
            if (num % 2 == 0)
                evenCount++;
            else
                oddCount++;
        }
        Console.WriteLine($"Четных чисел: {evenCount}, Нечетных чисел: {oddCount}");
        Console.WriteLine();

        Console.WriteLine("Задание 5");
        int[] times = { 120, 95, 110, 105, 100 };
        int fastest = times[0];
        for (int i = 1; i < times.Length; i++)
        {
            if (times[i] < fastest)
                fastest = times[i];
        }
        Console.WriteLine($"Самое быстрое время: {fastest} секунд");
        Console.WriteLine();

        Console.WriteLine("Задание 6");
        string[] results = { "win", "loss", "win", "win", "loss" };
        int wins = 0, losses = 0;
        foreach (string result in results)
        {
            if (result == "win")
                wins++;
            else if (result == "loss")
                losses++;
        }
        Console.WriteLine($"{wins} побед и {losses} поражений");
        Console.WriteLine();

        Console.WriteLine("Задание 7");
        int[] gameScores = { 15, 20, 25, 30, 10 };
        int sum = 0;
        foreach (int score in gameScores)
        {
            sum += score;
        }
        double average = (double)sum / gameScores.Length;
        Console.WriteLine($"Среднее количество очков: {average}");
        Console.WriteLine();

        Console.WriteLine("Задание 8");
        List<string> inventory = new List<string> { "Меч", "Ласточка", "Бомба", "Зелье Гром", "Ласточка" };
        Console.WriteLine("Исходный инвентарь: " + string.Join(", ", inventory));
        for (int i = 0; i < inventory.Count; i++)
        {
            if (inventory[i] == "Ласточка")
                inventory[i] = "Кошка";
        }
        Console.WriteLine("Обновленный инвентарь: " + string.Join(", ", inventory));
        Console.WriteLine();

        Console.WriteLine("Задание 9.");
        string[] companions = { "Garrus", "Tali", "Mordin", "Grunt", "Jack" };
        string[] roles = { "Лидер команды", "Техник", "Биотик", "Солдат", "Поддержка" };
        for (int i = 0; i < companions.Length && i < roles.Length; i++)
        {
            Console.WriteLine($"{roles[i]}: {companions[i]}");
        }
    }
}