using System;
using System.Collections.Generic;
using System.Text;

namespace DZ12Collection.Utils
{
    public static class WordCounter
    {
        public static Dictionary<string, int> CountWords(string text)
        {
            // Создаём словарь для хранения слов и их количества
            Dictionary<string, int> wordCount = new Dictionary<string, int>();

            // Проверка на пустой текст
            if (string.IsNullOrWhiteSpace(text))
            {
                return wordCount;
            }

            // Разделяем текст на слова
            // Разделители: пробел, табуляция, знаки препинания, перенос строки и т.д.
            char[] separators = new char[]
            {
                ' ', '\t', '\n', '\r',
                '.', ',', '!', '?', ';', ':',
                '(', ')', '[', ']', '{', '}',
                '"', '\'', '-', '—', '«', '»'
            };

            string[] words = text.Split(separators, StringSplitOptions.RemoveEmptyEntries);

            // Подсчитываем каждое слово
            foreach (string word in words)
            {
                // Приводим слово к нижнему регистру для регистронезависимого подсчёта
                string normalizedWord = word.ToLower();

                if (wordCount.ContainsKey(normalizedWord))
                {
                    // Если слово уже есть в словаре, увеличиваем счётчик
                    wordCount[normalizedWord]++;
                }
                else
                {
                    // Если слова нет, добавляем с счётчиком 1
                    wordCount.Add(normalizedWord, 1);
                }
            }

            return wordCount;
        }
        public static void PrintWordTable(Dictionary<string, int> wordCount)
        {
            if (wordCount.Count == 0)
            {
                Console.WriteLine("Текст не содержит слов.");
                return;
            }

            Console.WriteLine("\n========================================");
            Console.WriteLine("| {0,-20} | {1,10} |", "СЛОВО", "КОЛИЧЕСТВО");
            Console.WriteLine("========================================");

            foreach (var pair in wordCount)
            {
                Console.WriteLine("| {0,-20} | {1,10} |", pair.Key, pair.Value);
            }

            Console.WriteLine("========================================");
            Console.WriteLine("Всего уникальных слов: " + wordCount.Count);

            // Считаем общее количество слов
            int totalWords = 0;
            foreach (var pair in wordCount)
            {
                totalWords += pair.Value;
            }
            Console.WriteLine("Всего слов в тексте: " + totalWords);
        }
    }
}