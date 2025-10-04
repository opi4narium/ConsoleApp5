using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Введите строку:");
        string input = Console.ReadLine();
        char[] chars = input.ToCharArray();

        int wordCount = 0;
        bool inWord = false;
        foreach (char c in chars)
        {
            if (IsLetterOrDigit(c))
            {
                if (!inWord)
                {
                    wordCount++;
                    inWord = true;
                }
            }
            else
            {
                inWord = false;
            }
        }
        Console.WriteLine($"Количество слов: {wordCount}");

        char[] reversed = new char[chars.Length];
        for (int i = 0; i < chars.Length; i++)
        {
            reversed[i] = chars[chars.Length - 1 - i];
        }
        Console.WriteLine($"Перевёрнутая строка: {new string(reversed)}");

        int maxLen = 0, maxStart = 0;
        int currentLen = 0, currentStart = 0;
        for (int i = 0; i <= chars.Length; i++)
        {
            if (i < chars.Length && IsLetterOrDigit(chars[i]))
            {
                if (currentLen == 0) currentStart = i;
                currentLen++;
            }
            else
            {
                if (currentLen > maxLen)
                {
                    maxLen = currentLen;
                    maxStart = currentStart;
                }
                currentLen = 0;
            }
        }
        string longestWord = new string(chars, maxStart, maxLen);
        Console.WriteLine($"Самое длинное слово: {longestWord}");

        // 4. Проверка на палиндром
        char[] cleaned = new char[chars.Length];
        int len = 0;
        foreach (char c in chars)
        {
            if (IsLetterOrDigit(c))
            {
                cleaned[len++] = char.ToLower(c);
            }
        }
        bool isPalindrome = true;
        for (int i = 0; i < len / 2; i++)
        {
            if (cleaned[i] != cleaned[len - 1 - i])
            {
                isPalindrome = false;
                break;
            }
        }
        Console.WriteLine($"Является палиндромом: {isPalindrome}");
    }

    static bool IsLetterOrDigit(char c)
    {
        return (c >= 'А' && c <= 'я') || (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || char.IsDigit(c);
    }
}