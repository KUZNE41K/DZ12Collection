using System;
using System.Collections.Generic;
using System.Linq;
using DZ12Collection.Structures;
using DZ12Collection.Classes;
using DZ12Collection.Utils;

namespace DZ12Collection
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("ЗАДАНИЕ 2.1: РАБОТА СО СПИСКОМ ПОКАЗОВ ФИЛЬМОВ\n");

            // Создаём список для хранения объектов структуры FilmScreening
            List<FilmScreening> screenings = new List<FilmScreening>();

            // Заполняем список пятью экземплярами
            FillInitialScreenings(screenings);

            // Выводим начальный список
            Console.WriteLine("Начальный список показов:");
            DisplayScreenings(screenings);

            // Добавление нового экземпляра с клавиатуры
            Console.WriteLine("\n--- Добавление нового показа ---");
            AddNewScreening(screenings);

            // Сортировка по названию фильма (в порядке возрастания)
            Console.WriteLine("\n--- Сортировка по названию фильма ---");
            screenings = screenings.OrderBy(s => s.FilmName).ToList();
            DisplayScreenings(screenings);

            // Поиск и удаление по названию и дате с временем
            Console.WriteLine("\n--- Удаление показа ---");
            DeleteScreening(screenings);

            // Вывод итогового списка
            Console.WriteLine("\nИтоговый список показов:");
            DisplayScreenings(screenings);

            // Демонстрация метода CalculateRevenue
            Console.WriteLine("\n--- Демонстрация расчёта заработка ---");
            foreach (var screening in screenings)
            {
                Console.WriteLine(screening.FilmName + ":");
                Console.WriteLine("  Полный зал: " + screening.CalculateRevenue() + " руб.");
                Console.WriteLine("  50 зрителей: " + screening.CalculateRevenue(50) + " руб.");
                Console.WriteLine("  100 зрителей: " + screening.CalculateRevenue(100) + " руб.");
            }

            // ЗАДАНИЕ 2.2
            Console.WriteLine("\nЗАДАНИЕ 2.2: ОБОБЩЁННЫЙ КЛАСС «ПОКУПКА»\n");

            // Пример с безналичной оплатой
            Console.WriteLine("--- Безналичная оплата ---");
            CashlessPayment cashless = new CashlessPayment(
                1500.00,
                "1234567890123456",
                new DateTime(2022, 5, 15),
                "ИВАНОВ ИВАН ИВАНОВИЧ",
                123
            );

            Purchase<CashlessPayment> purchase1 = new Purchase<CashlessPayment>(
                "+7-999-123-45-67",
                cashless,
                1500.00
            );

            Console.WriteLine(purchase1.GetPurchaseInfo());

            // Пример с наличной оплатой
            Console.WriteLine("\n--- Наличная оплата ---");
            CashPayment cash = new CashPayment(2000.00, 500.00);

            Purchase<CashPayment> purchase2 = new Purchase<CashPayment>(
                "+7-888-234-56-78",
                cash,
                2000.00
            );

            Console.WriteLine(purchase2.GetPurchaseInfo());

            // Ввод данных с клавиатуры для покупки
            Console.WriteLine("\n--- Ввод данных покупки с клавиатуры ---");
            CreatePurchaseFromKeyboard();

            // ЗАДАНИЕ 2.3
            Console.WriteLine("\nЗАДАНИЕ 2.3: ПОДСЧЁТ СЛОВ В ТЕКСТЕ");

            Console.WriteLine("Введите текст для анализа (для завершения введите пустую строку):");
            Console.Write("> ");
            string userText = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(userText))
            {
                Dictionary<string, int> wordCount = WordCounter.CountWords(userText);
                WordCounter.PrintWordTable(wordCount);
            }
            else
            {
                Console.WriteLine("Текст не был введён.");
            }

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }

        // Заполнение списка начальными данными
        static void FillInitialScreenings(List<FilmScreening> list)
        {
            list.Add(new FilmScreening("Аватар", "Зал 1", new DateTime(2026, 12, 15, 18, 0, 0), 150, 350));
            list.Add(new FilmScreening("Барби", "Зал 2", new DateTime(2026, 12, 15, 19, 30, 0), 120, 400));
            list.Add(new FilmScreening("Дюна", "Зал 1", new DateTime(2026, 12, 16, 20, 0, 0), 150, 450));
            list.Add(new FilmScreening("Оппенгеймер", "Зал 3", new DateTime(2026, 12, 16, 21, 0, 0), 100, 500));
            list.Add(new FilmScreening("Человек-паук", "Зал 2", new DateTime(2026, 12, 17, 17, 0, 0), 120, 380));
        }

        // Вывод списка показов
        static void DisplayScreenings(List<FilmScreening> list)
        {
            if (list.Count == 0)
            {
                Console.WriteLine("Список пуст.");
                return;
            }

            for (int i = 0; i < list.Count; i++)
            {
                Console.WriteLine((i + 1) + ". " + list[i].Info);
            }
        }

        // Добавление нового показа с клавиатуры
        static void AddNewScreening(List<FilmScreening> list)
        {
            try
            {
                Console.Write("Введите название фильма: ");
                string filmName = Console.ReadLine();

                Console.Write("Введите номер зала: ");
                string hallNumber = Console.ReadLine();

                Console.Write("Введите дату (день.месяц.год): ");
                string datePart = Console.ReadLine();
                Console.Write("Введите время (часы:минуты): ");
                string timePart = Console.ReadLine();

                DateTime screeningDateTime = DateTime.Parse(datePart + " " + timePart);

                Console.Write("Введите количество мест в зале: ");
                int totalSeats = int.Parse(Console.ReadLine());

                Console.Write("Введите стоимость билета: ");
                double ticketPrice = double.Parse(Console.ReadLine());

                FilmScreening newScreening = new FilmScreening(filmName, hallNumber, screeningDateTime, totalSeats, ticketPrice);
                list.Add(newScreening);

                Console.WriteLine("Показ успешно добавлен!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка при вводе данных: " + ex.Message);
            }
        }

            // Удаление показа по названию и дате с временем
        static void DeleteScreening(List<FilmScreening> list)
        {
            Console.Write("Введите название фильма для удаления: ");
            string filmName = Console.ReadLine();

            Console.Write("Введите дату и время (день.месяц.год часы:минуты): ");
            string dateTimeInput = Console.ReadLine();

            DateTime screeningDateTime;
            if (!DateTime.TryParse(dateTimeInput, out screeningDateTime))
            {
                Console.WriteLine("Неверный формат даты и времени.");
                return;
            }

            // Поиск элемента
            FilmScreening? screeningToRemove = null;
            foreach (var screening in list)
            {
                if (screening.FilmName.Equals(filmName, StringComparison.OrdinalIgnoreCase) &&
                    screening.ScreeningDateTime == screeningDateTime)
                {
                    screeningToRemove = screening;
                    break;
                }
            }

            if (screeningToRemove.HasValue)
            {
                list.Remove(screeningToRemove.Value);
                Console.WriteLine("Показ успешно удалён!");
            }
            else
            {
                Console.WriteLine("Показ с указанным названием и датой не найден.");
            }
        }

        // Создание покупки с вводом данных с клавиатуры
        static void CreatePurchaseFromKeyboard()
        {
            try
            {
                Console.Write("Введите номер телефона покупателя: ");
                string phone = Console.ReadLine();

                Console.Write("Введите сумму покупки: ");
                double amount = double.Parse(Console.ReadLine());

                Console.Write("Выберите способ оплаты (1 - Безналичный, 2 - Наличный): ");
                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    Console.Write("Введите номер карты: ");
                    string cardNumber = Console.ReadLine();

                    Console.Write("Введите дату выдачи карты (день.месяц.год): ");
                    DateTime issueDate = DateTime.Parse(Console.ReadLine());

                    Console.Write("Введите ФИО владельца: ");
                    string cardholderName = Console.ReadLine();

                    Console.Write("Введите CVC-код: ");
                    int cvc = int.Parse(Console.ReadLine());

                    CashlessPayment payment = new CashlessPayment(amount, cardNumber, issueDate, cardholderName, cvc);
                    Purchase<CashlessPayment> purchase = new Purchase<CashlessPayment>(phone, payment, amount);

                    Console.WriteLine("\nИнформация о покупке:");
                    Console.WriteLine(purchase.GetPurchaseInfo());
                }
                else if (choice == "2")
                {
                    Console.Write("Введите сумму сдачи: ");
                    double change = double.Parse(Console.ReadLine());

                    CashPayment payment = new CashPayment(amount, change);
                    Purchase<CashPayment> purchase = new Purchase<CashPayment>(phone, payment, amount);

                    Console.WriteLine("\nИнформация о покупке:");
                    Console.WriteLine(purchase.GetPurchaseInfo());
                }
                else
                {
                    Console.WriteLine("Неверный выбор.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка при вводе данных: " + ex.Message);
            }
        }
    }
}