using System;
using System.Globalization;
using System.Text;

namespace Library
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            int[] ids = new int[100];
            string[] titles = new string[100];
            string[] authors = new string[100];
            int[] years = new int[100];
            string[] genres = new string[100];
            int[] copies = new int[100];
            bool[] issued = new bool[100];
            DateTime[] issueDates = new DateTime[100];
            int bookCount = 0;
            int nextId = 1;

            double[] bookPrices = new double[100];
            int priceCount = 0;
            bool running = true;

            while (running)
            {
                Console.WriteLine();
                Console.WriteLine("=== Бібліотека ===");
                Console.WriteLine("1. Показати всі книги");
                Console.WriteLine("2. Додати книгу");
                Console.WriteLine("3. Знайти книгу");
                Console.WriteLine("4. Змінити книгу");
                Console.WriteLine("5. Видалити книгу");
                Console.WriteLine("6. Підсумки");
                Console.WriteLine("7. Додати демонстраційні книги");
                Console.WriteLine("8. Завдання попередніх лабораторних");
                Console.WriteLine("0. Вихід");
                Console.Write("Ваш вибір: ");
                string choice = Console.ReadLine() ?? "";
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        PrintBooks(ids, titles, authors, years, genres, copies, issued, issueDates, bookCount);
                        Pause();
                        break;
                    case "2":
                        AddBook(ids, titles, authors, years, genres, copies, issued, issueDates, ref bookCount, ref nextId);
                        Pause();
                        break;
                    case "3":
                        SearchBooks(ids, titles, authors, years, genres, copies, issued, issueDates, bookCount);
                        Pause();
                        break;
                    case "4":
                        EditBook(ids, titles, authors, years, genres, copies, issued, issueDates, bookCount);
                        Pause();
                        break;
                    case "5":
                        DeleteBook(ids, titles, authors, years, genres, copies, issued, issueDates, ref bookCount);
                        Pause();
                        break;
                    case "6":
                        ShowBookStatistics(ids, genres, copies, issued, issueDates, bookCount);
                        Pause();
                        break;
                    case "7":
                        SeedBooks(ids, titles, authors, years, genres, copies, issued, issueDates, ref bookCount, ref nextId);
                        Pause();
                        break;
                    case "8":
                        OldMenu(bookPrices, ref priceCount);
                        break;
                    case "0":
                        running = false;
                        Console.WriteLine("Роботу завершено.");
                        break;
                    default:
                        Console.WriteLine("Немає такого пункту меню.");
                        Pause();
                        break;
                }
            }
        }

        static void SearchBooks(int[] ids, string[] titles, string[] authors,
            int[] years, string[] genres, int[] copies, bool[] issued,
            DateTime[] issueDates, int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Записів поки немає.");
                return;
            }

            Console.WriteLine("1. Пошук за частиною назви");
            Console.WriteLine("2. Пошук за кількістю примірників");
            Console.Write("Ваш вибір: ");
            string choice = Console.ReadLine() ?? "";
            int found = 0;

            if (choice == "1")
            {
                string query = ReadText("Частина назви: ");
                for (int i = 0; i < count; i++)
                {
                    if (titles[i].Contains(query))
                    {
                        if (found == 0) PrintBookHeader();
                        PrintBookRow(ids, titles, authors, years, genres, copies, issued, issueDates, i);
                        found++;
                    }
                }
            }
            else if (choice == "2")
            {
                int from = ReadInt("Примірників від: ", 0, 10000);
                int to = ReadInt("Примірників до: ", 0, 10000);
                if (from > to)
                {
                    Console.WriteLine("Нижня межа більша за верхню.");
                    return;
                }

                for (int i = 0; i < count; i++)
                {
                    if (copies[i] >= from && copies[i] <= to)
                    {
                        if (found == 0) PrintBookHeader();
                        PrintBookRow(ids, titles, authors, years, genres, copies, issued, issueDates, i);
                        found++;
                    }
                }
            }
            else
            {
                Console.WriteLine("Немає такого пункту.");
                return;
            }

            if (found == 0)
                Console.WriteLine("Книг не знайдено.");
            else
                Console.WriteLine($"Знайдено: {found}.");
        }

        static void PrintBookHeader()
        {
            Console.WriteLine($"{"№",4} {"Назва",-24} {"Автор",-23} {"Рік",5} {"Жанр",-12} {"Шт.",5} {"Видана",7} {"Дата видачі",12}");
            Console.WriteLine(new string('-', 103));
        }

        static void PrintBookRow(int[] ids, string[] titles, string[] authors,
            int[] years, string[] genres, int[] copies, bool[] issued,
            DateTime[] issueDates, int i)
        {
            string state = issued[i] ? "так" : "ні";
            string date = issued[i] ? issueDates[i].ToString("dd.MM.yyyy") : "-";
            Console.WriteLine($"{ids[i],4} {titles[i],-24} {authors[i],-23} {years[i],5} {genres[i],-12} {copies[i],5} {state,7} {date,12}");
        }

        static int FindBookIndex(int[] ids, int count, int id)
        {
            for (int i = 0; i < count; i++)
            {
                if (ids[i] == id)
                    return i;
            }
            return -1;
        }

        static void EditBook(int[] ids, string[] titles, string[] authors,
            int[] years, string[] genres, int[] copies, bool[] issued,
            DateTime[] issueDates, int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Записів поки немає.");
                return;
            }

            int id = ReadInt("Номер книги для зміни: ", 1, int.MaxValue);
            int index = FindBookIndex(ids, count, id);
            if (index == -1)
            {
                Console.WriteLine("Книги з таким номером немає.");
                return;
            }

            PrintBookHeader();
            PrintBookRow(ids, titles, authors, years, genres, copies, issued, issueDates, index);
            Console.WriteLine("Натисніть Enter, щоб залишити значення без змін.");

            string title = ReadTextOrKeep("Назва", titles[index]);
            string author = ReadTextOrKeep("Автор", authors[index]);
            int year = ReadIntOrKeep("Рік видання", years[index], 1500, DateTime.Today.Year);
            string genre = ReadTextOrKeep("Жанр", genres[index]);
            int amount = ReadIntOrKeep("Кількість примірників", copies[index], 1, 10000);
            bool isIssued = ReadYesNoOrKeep("Книга видана зараз", issued[index]);
            DateTime date = default;
            if (isIssued)
                date = ReadDateOrKeep("Дата видачі", issueDates[index]);

            titles[index] = title;
            authors[index] = author;
            years[index] = year;
            genres[index] = genre;
            copies[index] = amount;
            issued[index] = isIssued;
            issueDates[index] = date;
            Console.WriteLine($"Книгу №{id} змінено.");
        }

        static string ReadTextOrKeep(string name, string current)
        {
            Console.Write($"{name} [{current}]: ");
            string input = (Console.ReadLine() ?? "").Trim();
            return input.Length == 0 ? current : input;
        }

        static int ReadIntOrKeep(string name, int current, int min, int max)
        {
            while (true)
            {
                Console.Write($"{name} [{current}]: ");
                string input = (Console.ReadLine() ?? "").Trim();
                if (input.Length == 0)
                    return current;
                if (int.TryParse(input, out int value) && value >= min && value <= max)
                    return value;
                Console.WriteLine($"Потрібне ціле число від {min} до {max}.");
            }
        }

        static bool ReadYesNoOrKeep(string name, bool current)
        {
            while (true)
            {
                Console.Write($"{name} [{(current ? "так" : "ні")}]: ");
                string input = (Console.ReadLine() ?? "").Trim().ToLower();
                if (input.Length == 0) return current;
                if (input == "так") return true;
                if (input == "ні") return false;
                Console.WriteLine("Введіть так або ні.");
            }
        }

        static DateTime ReadDateOrKeep(string name, DateTime current)
        {
            while (true)
            {
                string previous = current == default ? "немає" : current.ToString("dd.MM.yyyy");
                Console.Write($"{name} [{previous}]: ");
                string input = (Console.ReadLine() ?? "").Trim();
                if (input.Length == 0 && current != default)
                    return current;
                if (DateTime.TryParseExact(input, "dd.MM.yyyy", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out DateTime date) && date <= DateTime.Today)
                    return date;
                Console.WriteLine("Введіть правильну дату у форматі дд.мм.рррр.");
            }
        }

        static void DeleteBook(int[] ids, string[] titles, string[] authors,
            int[] years, string[] genres, int[] copies, bool[] issued,
            DateTime[] issueDates, ref int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Записів поки немає.");
                return;
            }

            int id = ReadInt("Номер книги для видалення: ", 1, int.MaxValue);
            int index = FindBookIndex(ids, count, id);
            if (index == -1)
            {
                Console.WriteLine("Книги з таким номером немає.");
                return;
            }

            PrintBookRow(ids, titles, authors, years, genres, copies, issued, issueDates, index);
            Console.Write($"Справді видалити книгу №{id}? (так/ні): ");
            string answer = (Console.ReadLine() ?? "").Trim().ToLower();
            if (answer != "так")
            {
                Console.WriteLine("Видалення скасовано.");
                return;
            }

            for (int i = index; i < count - 1; i++)
            {
                ids[i] = ids[i + 1];
                titles[i] = titles[i + 1];
                authors[i] = authors[i + 1];
                years[i] = years[i + 1];
                genres[i] = genres[i + 1];
                copies[i] = copies[i + 1];
                issued[i] = issued[i + 1];
                issueDates[i] = issueDates[i + 1];
            }
            count--;
            ids[count] = 0;
            titles[count] = "";
            authors[count] = "";
            years[count] = 0;
            genres[count] = "";
            copies[count] = 0;
            issued[count] = false;
            issueDates[count] = default;
            Console.WriteLine($"Книгу №{id} видалено. Залишилося записів: {count}.");
        }

        static void ShowBookStatistics(int[] ids, string[] genres, int[] copies,
            bool[] issued, DateTime[] dates, int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Записів поки немає.");
                return;
            }

            string[] genreNames = new string[100];
            int[] genreCounts = new int[100];
            CalculateBookStatistics(ids, genres, copies, issued, dates, count,
                genreNames, genreCounts, out int uniqueGenres,
                out int totalCopies, out int overdue, out int minCopies, out int minId,
                out int maxCopies, out int maxId, out double average);

            Console.WriteLine($"Кількість записів: {count}");
            Console.WriteLine($"Усього примірників: {totalCopies}");
            Console.WriteLine("Книги за жанрами:");
            for (int i = 0; i < uniqueGenres; i++)
                Console.WriteLine($"{genreNames[i]}: {genreCounts[i]}");
            Console.WriteLine($"Видані понад 14 днів: {overdue}");
            Console.WriteLine($"Максимум примірників: {maxCopies}, книга №{maxId}");
            Console.WriteLine($"Мінімум примірників: {minCopies}, книга №{minId}");
            Console.WriteLine($"Середня кількість примірників: {average:F2}");
        }

        static void CalculateBookStatistics(int[] ids, string[] genres, int[] copies,
            bool[] issued, DateTime[] dates, int count, string[] genreNames,
            int[] genreCounts, out int uniqueCount, out int totalCopies,
            out int overdue, out int minCopies, out int minId,
            out int maxCopies, out int maxId, out double average)
        {
            uniqueCount = 0;
            totalCopies = 0;
            overdue = 0;
            minCopies = 0;
            minId = 0;
            maxCopies = 0;
            maxId = 0;
            average = 0;

            for (int i = 0; i < count; i++)
            {
                totalCopies += copies[i];
                if (issued[i] && (DateTime.Today - dates[i]).TotalDays > 14)
                    overdue++;

                if (i == 0 || copies[i] < minCopies)
                {
                    minCopies = copies[i];
                    minId = ids[i];
                }
                if (i == 0 || copies[i] > maxCopies)
                {
                    maxCopies = copies[i];
                    maxId = ids[i];
                }

                int j = 0;
                while (j < uniqueCount && !genreNames[j].Equals(genres[i], StringComparison.OrdinalIgnoreCase))
                    j++;
                if (j == uniqueCount)
                {
                    genreNames[j] = genres[i];
                    genreCounts[j] = 0;
                    uniqueCount++;
                }
                genreCounts[j]++;
            }

            if (count > 0)
                average = (double)totalCopies / count;
        }

        static void OldMenu(double[] bookPrices, ref int count)
        {
            bool running = true;
            while (running)
            {
                Console.WriteLine();
                Console.WriteLine("=== Попередні лабораторні ===");
                Console.WriteLine("1. Довідка про програму");
                Console.WriteLine("2. Табулювання вартості доставки книг");
                Console.WriteLine("3. Таблиця видач за жанрами й днями");
                Console.WriteLine("4. Додати вартість доставки");
                Console.WriteLine("5. Показати вартості");
                Console.WriteLine("6. Найбільша вартість");
                Console.WriteLine("7. Видалити вартість за номером");
                Console.WriteLine("8. Дослід з параметрами");
                Console.WriteLine("0. Повернутися");
                Console.Write("Ваш вибір: ");
                string choice = Console.ReadLine() ?? "";
                Console.WriteLine();

                switch (choice)
                {
                    case "1": ShowAbout(); Pause(); break;
                    case "2": ShowCostTable(); Pause(); break;
                    case "3": ShowIssueTable(); Pause(); break;
                    case "4":
                        if (count >= bookPrices.Length)
                            Console.WriteLine("Масив заповнений.");
                        else
                        {
                            double value = ReadDouble("Вартість доставки, грн: ", 0, 100000);
                            AddValue(bookPrices, ref count, value);
                            Console.WriteLine($"Додано. Усього значень: {count}");
                        }
                        Pause();
                        break;
                    case "5": PrintValues(bookPrices, count); Pause(); break;
                    case "6":
                        FindMax(bookPrices, count, out double max, out int number);
                        if (number == -1)
                            Console.WriteLine("Значень ще немає.");
                        else
                            Console.WriteLine($"Максимум: {max:F2} грн, номер: {number}");
                        Pause();
                        break;
                    case "7":
                        int position = ReadInt("Номер значення для видалення (1-100): ", 1, 100);
                        RemoveAt(bookPrices, ref count, position - 1);
                        Pause();
                        break;
                    case "8":
                        int oldNumber = 10;
                        double[] example = { 10, 20 };
                        Console.WriteLine($"Число до виклику: {oldNumber}");
                        ChangeNumber(oldNumber);
                        Console.WriteLine($"Число після виклику: {oldNumber}");
                        Console.WriteLine($"Масив до виклику: {example[0]}");
                        ChangeFirst(example);
                        Console.WriteLine($"Масив після виклику: {example[0]}");
                        Pause();
                        break;
                    case "0": running = false; break;
                    default:
                        Console.WriteLine("Немає такого пункту меню.");
                        Pause();
                        break;
                }
            }
        }

        static void PrintBooks(int[] ids, string[] titles, string[] authors,
            int[] years, string[] genres, int[] copies, bool[] issued,
            DateTime[] issueDates, int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Записів поки немає.");
                return;
            }

            Console.WriteLine($"{"№",4} {"Назва",-24} {"Автор",-23} {"Рік",5} {"Жанр",-12} {"Шт.",5} {"Видана",7} {"Дата видачі",12}");
            Console.WriteLine(new string('-', 103));
            for (int i = 0; i < count; i++)
            {
                string state = issued[i] ? "так" : "ні";
                string date = issued[i] ? issueDates[i].ToString("dd.MM.yyyy") : "-";
                Console.WriteLine($"{ids[i],4} {titles[i],-24} {authors[i],-23} {years[i],5} {genres[i],-12} {copies[i],5} {state,7} {date,12}");
            }
            Console.WriteLine($"Записів: {count}");
            PrintSummary(genres, copies, issued, issueDates, count);
        }

        static void AddBook(int[] ids, string[] titles, string[] authors,
            int[] years, string[] genres, int[] copies, bool[] issued,
            DateTime[] issueDates, ref int count, ref int nextId)
        {
            if (count >= ids.Length)
            {
                Console.WriteLine("Сховище заповнене. Більше 100 книг додати не можна.");
                return;
            }

            string title = ReadText("Назва книги: ");
            string author = ReadText("Автор: ");
            int year = ReadInt("Рік видання: ", 1500, DateTime.Today.Year);
            string genre = ReadText("Жанр: ");
            int amount = ReadInt("Кількість примірників (1-10000): ", 1, 10000);
            bool isIssued = ReadYesNo("Книга видана зараз (так/ні): ");
            DateTime date = default;
            if (isIssued)
                date = ReadDate("Дата видачі (дд.мм.рррр): ");

            ids[count] = nextId;
            titles[count] = title;
            authors[count] = author;
            years[count] = year;
            genres[count] = genre;
            copies[count] = amount;
            issued[count] = isIssued;
            issueDates[count] = date;
            count++;
            nextId++;

            Console.WriteLine($"Книгу додано. Інвентарний номер: {ids[count - 1]}");
        }

        static string ReadText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string value = (Console.ReadLine() ?? "").Trim();
                if (value.Length > 0)
                    return value;
                Console.WriteLine("Поле не може бути порожнім.");
            }
        }

        static bool ReadYesNo(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string value = (Console.ReadLine() ?? "").Trim().ToLower();
                if (value == "так")
                    return true;
                if (value == "ні")
                    return false;
                Console.WriteLine("Введіть так або ні.");
            }
        }

        static DateTime ReadDate(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string value = Console.ReadLine() ?? "";
                if (DateTime.TryParseExact(value, "dd.MM.yyyy", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out DateTime date) && date <= DateTime.Today)
                    return date;
                Console.WriteLine("Введіть дійсну дату у форматі дд.мм.рррр, не пізніше сьогодні.");
            }
        }

        static void SeedBooks(int[] ids, string[] titles, string[] authors,
            int[] years, string[] genres, int[] copies, bool[] issued,
            DateTime[] issueDates, ref int count, ref int nextId)
        {
            string[] demoTitles = { "Тигролови", "Місто", "Лісова пісня", "Кайдашева сім'я", "Захар Беркут", "Енеїда" };
            string[] demoAuthors = { "Іван Багряний", "В. Підмогильний", "Леся Українка", "І. Нечуй-Левицький", "Іван Франко", "І. Котляревський" };
            int[] demoYears = { 1944, 1928, 1911, 1879, 1883, 1798 };
            string[] demoGenres = { "Роман", "Роман", "Драма", "Повість", "Повість", "Поема" };
            int[] demoCopies = { 3, 4, 2, 5, 2, 3 };
            bool[] demoIssued = { true, false, true, false, true, false };
            int[] daysAgo = { 20, 0, 7, 0, 18, 0 };
            int added = 0;

            for (int i = 0; i < demoTitles.Length; i++)
            {
                if (count >= ids.Length)
                    break;
                ids[count] = nextId;
                titles[count] = demoTitles[i];
                authors[count] = demoAuthors[i];
                years[count] = demoYears[i];
                genres[count] = demoGenres[i];
                copies[count] = demoCopies[i];
                issued[count] = demoIssued[i];
                issueDates[count] = demoIssued[i] ? DateTime.Today.AddDays(-daysAgo[i]) : default;
                count++;
                nextId++;
                added++;
            }
            Console.WriteLine($"Додано демонстраційних книг: {added}.");
        }

        static int CountByGenre(string[] genres, int[] copies, int count, string genre)
        {
            int sum = 0;
            for (int i = 0; i < count; i++)
                if (genres[i].Equals(genre, StringComparison.OrdinalIgnoreCase))
                    sum += copies[i];
            return sum;
        }

        static int CountOverdue(bool[] issued, DateTime[] dates, int count)
        {
            int result = 0;
            for (int i = 0; i < count; i++)
                if (issued[i] && (DateTime.Today - dates[i]).TotalDays > 14)
                    result++;
            return result;
        }

        static void PrintSummary(string[] genres, int[] copies, bool[] issued,
            DateTime[] dates, int count)
        {
            Console.WriteLine();
            Console.WriteLine("Кількість примірників за жанрами:");
            for (int i = 0; i < count; i++)
            {
                bool seen = false;
                for (int j = 0; j < i; j++)
                    if (genres[i].Equals(genres[j], StringComparison.OrdinalIgnoreCase))
                        seen = true;
                if (!seen)
                    Console.WriteLine($"{genres[i]}: {CountByGenre(genres, copies, count, genres[i])}");
            }
            Console.WriteLine($"Видано понад 14 днів: {CountOverdue(issued, dates, count)}");
        }

        static void ShowAbout()
        {
            Console.WriteLine("Тема проєкту: Бібліотека");
            Console.WriteLine("Головна сутність: книга");
            Console.WriteLine("Поля книги:");
            Console.WriteLine("Інвентарний номер — int");
            Console.WriteLine("Назва — string");
            Console.WriteLine("Автор — string");
            Console.WriteLine("Рік видання — int");
            Console.WriteLine("Жанр — string");
            Console.WriteLine("Кількість примірників — int");
            Console.WriteLine("Чи видана зараз — bool");
            Console.WriteLine("Дата видачі — DateTime (для контролю 14 днів)");
            Console.WriteLine("Майбутній підсумок: книги за жанрами і прострочені видачі.");
        }

        static void ShowCostTable()
        {
            Console.WriteLine("Таблиця вартості доставки книг за вагою посилки");
            double from = ReadDouble("Початкова вага, кг: ", 0.01, 10000);
            double to = ReadDouble("Кінцева вага, кг: ", from, 10000);
            double step = ReadDouble("Крок, кг: ", 0.000001, 10000);

            double steps = (to - from) / step;
            if (steps < 7 || steps > 99)
            {
                Console.WriteLine("Потрібно від 8 до 100 рядків таблиці.");
                return;
            }

            PrintCostTable(from, to, step);
        }

        static double CalculateDeliveryCost(double weight, double rate, double basePrice)
        {
            return basePrice + weight * rate;
        }

        static void PrintCostTable(double from, double to, double step)
        {
            Console.WriteLine();
            Console.WriteLine($"{"Вага, кг",12}{"Вартість, грн",18}");
            Console.WriteLine(new string('-', 30));

            for (int i = 0; i <= 99; i++)
            {
                double weight = from + i * step;
                if (weight > to + 0.000001)
                {
                    break;
                }

                double price = CalculateDeliveryCost(weight, 25, 40);
                Console.WriteLine($"{weight,12:F2}{price,18:F2}");
            }
        }

        static void ShowIssueTable()
        {
            Console.WriteLine("Демонстраційна таблиця видач книг");
            int rows = ReadInt("Кількість жанрів (1-10): ", 1, 10);
            int columns = ReadInt("Кількість днів (1-7): ", 1, 7);

            string[] genres = { "Роман", "Поезія", "Казка", "Наука", "Історія", "Детектив", "Фентезі", "Довідник", "Драма", "Біографія" };

            Console.WriteLine();
            Console.Write($"{"Жанр / день",-14}");
            for (int j = 1; j <= columns; j++)
            {
                Console.Write($"{j,8}");
            }
            Console.WriteLine($"{"Разом",10}");

            int all = 0;
            for (int i = 0; i < rows; i++)
            {
                Console.Write($"{genres[i],-14}");
                int rowSum = 0;
                for (int j = 1; j <= columns; j++)
                {
                    int books = CalculateIssueCount(i + 1, j);
                    Console.Write($"{books,8}");
                    rowSum += books;
                }
                Console.WriteLine($"{rowSum,10}");
                all += rowSum;
            }

            Console.Write($"{"Разом",-14}");
            for (int j = 1; j <= columns; j++)
            {
                int columnSum = 0;
                for (int i = 0; i < rows; i++)
                {
                    columnSum += CalculateIssueCount(i + 1, j);
                }
                Console.Write($"{columnSum,8}");
            }
            Console.WriteLine($"{all,10}");
        }

        static int CalculateIssueCount(int genreNumber, int day)
        {
            return genreNumber * day;
        }

        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine() ?? "";

                if (!double.TryParse(input, out double value))
                {
                    Console.WriteLine("Помилка: введіть число.");
                }
                else if (value < min || value > max || double.IsNaN(value))
                {
                    Console.WriteLine($"Помилка: число має бути від {min} до {max}.");
                }
                else
                {
                    return value;
                }
            }
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine() ?? "";

                if (!int.TryParse(input, out int value))
                {
                    Console.WriteLine("Помилка: введіть ціле число.");
                }
                else if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: число має бути від {min} до {max}.");
                }
                else
                {
                    return value;
                }
            }
        }

        static void AddValue(double[] values, ref int count, double value)
        {
            if (count >= values.Length)
            {
                Console.WriteLine("Масив заповнений.");
                return;
            }

            values[count] = value;
            count++;
        }

        static void PrintValues(double[] values, int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Значень поки немає.");
                return;
            }

            Console.WriteLine($"{"Номер",8}{"Вартість, грн",18}");
            Console.WriteLine(new string('-', 26));
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"{i + 1,8}{values[i],18:F2}");
            }
        }

        static void FindMax(double[] values, int count, out double max, out int number)
        {
            max = 0;
            number = -1;
            if (count == 0)
            {
                return;
            }

            max = values[0];
            number = 1;
            for (int i = 1; i < count; i++)
            {
                if (values[i] > max)
                {
                    max = values[i];
                    number = i + 1;
                }
            }
        }

        static void ChangeNumber(int number)
        {
            number = number + 100;
        }

        static void ChangeFirst(double[] values)
        {
            values[0] = values[0] + 100;
        }

        static void RemoveAt(double[] values, ref int count, int index)
        {
            if (index < 0 || index >= count)
            {
                Console.WriteLine("Неправильний номер. Нічого не видалено.");
                return;
            }

            for (int i = index; i < count - 1; i++)
            {
                values[i] = values[i + 1];
            }
            count--;
            values[count] = 0;
            Console.WriteLine("Значення видалено.");
        }

        static void Pause()
        {
            Console.WriteLine();
            Console.WriteLine("Натисніть Enter, щоб повернутися в меню...");
            Console.ReadLine();
            Console.Clear();
        }
    }
}
