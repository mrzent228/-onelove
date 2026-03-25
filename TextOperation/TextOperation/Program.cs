using System;
using System.IO;
using System.Text;

class Program
{
    public delegate string TextOperation(string text);

    static void Main()
    {
        // Для ПД-22
        string inputFile = "textPD22.txt";
        string outputFile = "resultPD22.txt";

        // 1. Перевіряємо чи є файл (якщо ні - створюємо з твоїм текстом)
        if (!File.Exists(inputFile))
        {
            string content = "C# is the backbone of modern development, from enterprise apps to indie games.\n" +
                             "With its elegant syntax and powerful .NET ecosystem, it turns complex ideas into reality.\n" +
                             "It’s where performance meets developer productivity.\n" +
                             "PD22";
            File.WriteAllText(inputFile, content, Encoding.UTF8);
        }

        // 2. Очищаємо файл результатів
        File.WriteAllText(outputFile, string.Empty);

        // 3. Викликаємо ProcessFile 3 рази з різними операціями
        Console.WriteLine("Обробка тексту...");

        ProcessFile(inputFile, outputFile, ToUpperCase);
        ProcessFile(inputFile, outputFile, CountChars);
        ProcessFile(inputFile, outputFile, CountWords);

        Console.WriteLine("Готово! Перевір файл resultPD21.txt");
    }

    // Операція 1: Рядок у UPPERCASE
    static string ToUpperCase(string text) => "UPPERCASE:\n" + text.ToUpper();

    // Операція 2: Кількість символів
    static string CountChars(string text) => "Кількість символів у файлі: " + text.Length;

    // Операція 3: Кількість слів
    static string CountWords(string text)
    {
        // Розбиваємо за пробілами та переносами рядків
        var words = text.Split(new[] { ' ', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
        return "Кількість слів у файлі: " + words.Length;
    }

    static void ProcessFile(string inputPath, string outputPath, TextOperation operation)
    {
        try
        {
            string text = File.ReadAllText(inputPath);
            string result = operation(text);

            // Дописуємо (Append), щоб результати всіх 3 операцій були в одному файлі
            File.AppendAllText(outputPath, result + "\n" + new string(' ', 20) + "\n");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Помилка: {ex.Message}");
        }
    }
}