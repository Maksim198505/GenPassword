using System;
using System.IO;
using System.Text;

class Program
{
    const string Digits = "0123456789";
    const string Alphabet = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";
    const string Symbols = "!@#$%^&*()_+-={};':\"|,./<>?";
    const string FilePath = "passwords.txt";

    static void Main()
    {
        try
        {
            Console.Write("Введите длину пароля: ");
            if (!int.TryParse(Console.ReadLine(), out int passwordLength) || passwordLength <= 0)
            {
                Console.WriteLine("Некорректная длина. Используйте положительное число.");
                return;
            }

            Console.WriteLine("Из чего будет состоять пароль?");
            Console.WriteLine("1. Только цифры");
            Console.WriteLine("2. Только буквы");
            Console.WriteLine("3. Цифры и буквы");
            Console.WriteLine("4. Цифры и спецсимволы");
            Console.WriteLine("5. Буквы и спецсимволы");
            Console.WriteLine("6. Все наборы");

            Console.Write("Выберите вариант (число): ");
            if (!int.TryParse(Console.ReadLine(), out int charSet) || charSet < 1 || charSet > 6)
            {
                Console.WriteLine("Неверный выбор варианта.");
                return;
            }

            string passwordCharSet = BuildCharSet(charSet);
            if (string.IsNullOrEmpty(passwordCharSet))
            {
                Console.WriteLine("Пустой набор символов.");
                return;
            }

            var random = new Random();
            var passwords = new string[10000];

            // Цикл из 10 000 повторений
            for (int i = 0; i < 10000; i++)
            {
                passwords[i] = GeneratePassword(random, passwordCharSet, passwordLength);
                Console.WriteLine($"Пароль {i + 1}: {passwords[i]}");
            }

            SavePasswordsToFile(passwords);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Произошла ошибка: {ex.Message}");
        }
    }

    static string BuildCharSet(int charSet)
    {
        if (charSet == 1) return Digits;
        if (charSet == 2) return Alphabet;
        if (charSet == 3) return Digits + Alphabet;
        if (charSet == 4) return Digits + Symbols;
        if (charSet == 5) return Alphabet + Symbols;
        if (charSet == 6) return Digits + Alphabet + Symbols;
        return "";
    }

    static string GeneratePassword(Random random, string charSet, int length)
    {
        var password = new StringBuilder(length);
        for (int i = 0; i < length; i++)
        {
            int index = random.Next(charSet.Length);
            password.Append(charSet[index]);
        }
        return password.ToString();
    }

    static void SavePasswordsToFile(string[] passwords)
    {
        foreach (var pwd in passwords)
        {
            File.AppendAllText(FilePath, pwd + Environment.NewLine);
        }
        Console.WriteLine($"10 000 паролей сохранены в файл: {Path.GetFullPath(FilePath)}");
    }
}
