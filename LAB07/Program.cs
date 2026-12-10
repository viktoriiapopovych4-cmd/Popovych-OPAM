using System;
using System.Globalization;
using System.Text;
using System.IO;

namespace Library
{
    internal class Program
    {
        const int Capacity = 100;
        const int CatCapacity = 20;
        const int UserCapacity = 20;
        static int[] ids = new int[Capacity];
        static string[] titles = new string[Capacity];
        static string[] authors = new string[Capacity];
        static int[] years = new int[Capacity];
        static string[] genres = new string[Capacity];
        static int[] categoryCodes = new int[Capacity];
        static int[] copies = new int[Capacity];
        static bool[] issued = new bool[Capacity];
        static DateTime[] issueDates = new DateTime[Capacity];
        static int count = 0;
        static int nextId = 1;
        static double[] oldPrices = new double[Capacity];
        static int oldCount = 0;
        static int[] catIds = new int[CatCapacity];
        static string[] catNames = new string[CatCapacity];
        static bool[] catActive = new bool[CatCapacity];
        static int catCount = 0;
        static int nextCatId = 1;
        static int[] userIds = new int[UserCapacity];
        static string[] logins = new string[UserCapacity];
        static int[] hashes = new int[UserCapacity];
        static string[] fullNames = new string[UserCapacity];
        static string[] roles = new string[UserCapacity];
        static bool[] userActive = new bool[UserCapacity];
        static int userCount = 0;
        static int nextUserId = 1;
        static int currentUser = -1;
        static bool requireLogin = true;
        static bool dirty = false;

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("Каталог файлів: " + AppContext.BaseDirectory);
            LoadAll();
            if (catCount == 0) AddDefaultCategories();
            if (userCount == 0) AddFirstAdmin();
            currentUser = Authenticate();
            if (currentUser == -1) return;
            bool running = true;
            while (running)
            {
                Console.WriteLine();
                Console.WriteLine("=== Бібліотека ===");
                Console.WriteLine("Користувач: " + logins[currentUser] + " (" + roles[currentUser] + ")");
                Console.WriteLine("1. Показати всі книги");
                if (IsAdmin()) Console.WriteLine("2. Додати книгу");
                Console.WriteLine("3. Знайти книгу");
                if (IsAdmin())
                {
                    Console.WriteLine("4. Змінити книгу");
                    Console.WriteLine("5. Видалити книгу");
                }
                Console.WriteLine("6. Зведення / підсумки");
                if (IsAdmin()) Console.WriteLine("7. Зберегти дані");
                if (IsAdmin()) Console.WriteLine("8. Завантажити дані");
                Console.WriteLine("9. Обмін CSV");
                if (IsAdmin()) Console.WriteLine("11. Довідник жанрів");
                if (IsAdmin()) Console.WriteLine("12. Додати демонстраційні книги");
                Console.WriteLine("13. Завдання лабораторних №7–9");
                Console.WriteLine("14. Коди символів і UTF-8");
                Console.WriteLine("15. Змінити пароль");
                Console.WriteLine("16. Самоперевірка даних");
                Console.WriteLine("0. Вихід");
                Console.Write("Ваш вибір: ");
                string choice = Console.ReadLine() ?? "";
                Console.WriteLine();
                switch (choice)
                {
                    case "1": PrintBooks(); Pause(); break;
                    case "2": AddBook(); Pause(); break;
                    case "3": SearchBooks(); Pause(); break;
                    case "4": EditBook(); Pause(); break;
                    case "5": DeleteBook(); Pause(); break;
                    case "6": Console.WriteLine("1 — зведена таблиця, 2 — підсумки");
                        if (Console.ReadLine() == "1") ShowPivot(); else ShowStatistics();
                        Pause(); break;
                    case "7": if (IsAdmin()) SaveAll(); Pause(); break;
                    case "8": if (IsAdmin()) LoadAll(); Pause(); break;
                    case "9": CsvMenu(); Pause(); break;
                    case "11": CategoryMenu(); Pause(); break;
                    case "12": SeedBooks(); Pause(); break;
                    case "13": OldMenu(oldPrices, ref oldCount); break;
                    case "14": ShowEncoding(); Pause(); break;
                    case "15": ChangePassword(); Pause(); break;
                    case "16": SelfCheck(); Pause(); break;
                    case "0":
                        if (dirty && ReadYesNo("Є незбережені зміни. Зберегти? (так/ні): ")) SaveAll();
                        running = false; break;
                    default: Console.WriteLine("Такого пункту немає."); Pause(); break;
                }
            }
            Console.WriteLine("Роботу завершено.");
        }

        static bool IsAdmin()
        {
            if (!requireLogin) return true;
            return currentUser >= 0 && roles[currentUser] == "адміністратор";
        }

        static bool RequireAdmin()
        {
            if (IsAdmin()) return true;
            Console.WriteLine("Недостатньо прав для цієї дії.");
            return false;
        }

        static int FindBook(int id)
        {
            for (int i = 0; i < count; i++) if (ids[i] == id) return i;
            return -1;
        }

        static string ReadText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = (Console.ReadLine() ?? "").Trim();
                text = Normalize(text);
                if (text.Length > 0 && text.Length <= 80) return text;
                Console.WriteLine("Введіть від 1 до 80 символів.");
            }
        }

        static bool ReadYesNo(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = (Console.ReadLine() ?? "").Trim().ToLower();
                if (text == "так") return true;
                if (text == "ні") return false;
                Console.WriteLine("Введіть так або ні.");
            }
        }

        static DateTime ReadDate(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = Console.ReadLine() ?? "";
                if (DateTime.TryParseExact(text, "dd.MM.yyyy", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out DateTime value) && value <= DateTime.Today)
                    return value;
                Console.WriteLine("Введіть дійсну дату не пізніше сьогодні (дд.мм.рррр).");
            }
        }

        static void PrintHeader()
        {
            Console.WriteLine($"{"№",4} {"Назва",-24} {"Автор",-24} {"Рік",5} {"Жанр",-16} {"Шт.",5} {"Вид.",5} {"Дата",12}");
            Console.WriteLine(new string('-', 110));
        }

        static void PrintRow(int i)
        {
            string status = issued[i] ? "так" : "ні";
            string date = issued[i] ? issueDates[i].ToString("dd.MM.yyyy") : "-";
            Console.WriteLine($"{ids[i],4} {Fit(titles[i],24)} {Fit(authors[i],24)} {years[i],5} {Fit(genres[i],16)} {copies[i],5} {status,5} {date,12}");
        }

        static void PrintBooks()
        {
            if (count == 0) { Console.WriteLine("Записів поки немає."); return; }
            PrintHeader();
            for (int i = 0; i < count; i++) PrintRow(i);
            Console.WriteLine("Кількість записів: " + count);
            ShowStatistics();
        }

        static void AddBook()
        {
            if (!RequireAdmin()) return;
            if (count >= Capacity) { Console.WriteLine("Сховище заповнене (100 книг)."); return; }
            if (CountActiveCategories() == 0)
            {
                Console.WriteLine("Немає активних жанрів. Спочатку додайте жанр у довідник.");
                return;
            }
            string title = ReadValidName("Назва книги: ");
            string author = ReadValidName("Автор: ");
            int year = ReadInt("Рік видання: ", 1500, DateTime.Today.Year);
            int cat = SelectCategory();
            string genre = CategoryName(cat);
            int amount = ReadInt("Кількість примірників: ", 1, 10000);
            bool borrowed = ReadYesNo("Книга видана (так/ні): ");
            DateTime date = borrowed ? ReadDate("Дата видачі (дд.мм.рррр): ") : default;
            ids[count] = nextId;
            titles[count] = title;
            authors[count] = author;
            years[count] = year;
            genres[count] = genre;
            categoryCodes[count] = cat;
            copies[count] = amount;
            issued[count] = borrowed;
            issueDates[count] = date;
            count++;
            nextId++;
            dirty = true;
            Console.WriteLine("Додано книгу №" + ids[count - 1]);
        }

        static void SeedBooks()
        {
            if (!RequireAdmin()) return;
            string[] demoTitles = { "Тигролови", "Місто", "Лісова пісня", "Кайдашева сім'я", "Захар Беркут", "Енеїда" };
            string[] demoAuthors = { "Іван Багряний", "Валер'ян Підмогильний", "Леся Українка", "Іван Нечуй-Левицький", "Іван Франко", "Іван Котляревський" };
            int[] demoYears = { 1944, 1928, 1911, 1879, 1883, 1798 };
            string[] demoGenres = { "Роман", "Роман", "Драма", "Повість", "Повість", "Поема" };
            int[] demoCopies = { 3, 4, 2, 5, 2, 3 };
            int[] days = { 20, 0, 7, 0, 18, 0 };
            int added = 0;
            for (int i = 0; i < demoTitles.Length && count < Capacity; i++)
            {
                int cat = FindCategoryByName(demoGenres[i]);
                if (cat == -1) continue;
                int catId = catIds[cat];
                ids[count] = nextId++;
                titles[count] = demoTitles[i];
                authors[count] = demoAuthors[i];
                years[count] = demoYears[i];
                genres[count] = demoGenres[i];
                categoryCodes[count] = catId;
                copies[count] = demoCopies[i];
                issued[count] = days[i] > 0;
                issueDates[count] = days[i] > 0 ? DateTime.Today.AddDays(-days[i]) : default;
                count++;
                added++;
            }
            if (added > 0) dirty = true;
            Console.WriteLine("Додано демонстраційних книг: " + added);
        }

        static void SearchBooks()
        {
            if (count == 0) { Console.WriteLine("Записів немає."); return; }
            Console.WriteLine("1 — за назвою");
            Console.WriteLine("2 — за кількістю примірників");
            Console.WriteLine("3 — одразу за назвою, автором і жанром");
            Console.Write("Вибір: ");
            string choice = Console.ReadLine() ?? "";
            int found = 0;
            string query = "";
            int from = 0;
            int to = 0;
            bool starts = false;
            if (choice == "1" || choice == "3")
            {
                query = ReadText("Запит: ");
                query = Normalize(query);
                starts = ReadYesNo("Шукати тільки з початку (так/ні): ");
            }
            else if (choice == "2")
            {
                from = ReadInt("Від: ", 0, 10000);
                to = ReadInt("До: ", 0, 10000);
                if (from > to) { Console.WriteLine("Нижня межа більша за верхню."); return; }
            }
            else { Console.WriteLine("Такого способу немає."); return; }
            for (int i = 0; i < count; i++)
            {
                bool match = false;
                string where = "";
                if (choice == "1" || choice == "3")
                {
                    if (TextMatches(titles[i], query, starts)) where = "назва";
                    if (choice == "3" && TextMatches(authors[i], query, starts)) where += (where.Length > 0 ? ", " : "") + "автор";
                    if (choice == "3" && TextMatches(genres[i], query, starts)) where += (where.Length > 0 ? ", " : "") + "жанр";
                    match = where.Length > 0;
                }
                if (choice == "2") match = copies[i] >= from && copies[i] <= to;
                if (match)
                {
                    if (found == 0) PrintHeader();
                    PrintRow(i);
                    if (where.Length > 0) Console.WriteLine("Збіг: " + where);
                    found++;
                }
            }
            Console.WriteLine(found == 0 ? "Нічого не знайдено." : "Знайдено: " + found);
        }

        static string ReadOptional(string prompt, string original)
        {
            Console.Write(prompt + " [" + original + "]: ");
            string value = (Console.ReadLine() ?? "").Trim();
            value = Normalize(value);
            return value.Length == 0 ? original : value;
        }

        static int ReadOptionalInt(string prompt, int original, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt + " [" + original + "]: ");
                string text = (Console.ReadLine() ?? "").Trim();
                if (text == "") return original;
                if (int.TryParse(text, out int value) && value >= min && value <= max) return value;
                Console.WriteLine("Неправильне число.");
            }
        }

        static bool ReadOptionalBool(string prompt, bool original)
        {
            while (true)
            {
                Console.Write(prompt + " [" + (original ? "так" : "ні") + "]: ");
                string value = (Console.ReadLine() ?? "").Trim().ToLower();
                if (value == "") return original;
                if (value == "так") return true;
                if (value == "ні") return false;
                Console.WriteLine("Введіть так або ні.");
            }
        }

        static void EditBook()
        {
            if (!RequireAdmin()) return;
            if (count == 0) { Console.WriteLine("Книг немає."); return; }
            int id = ReadInt("Номер книги: ", 1, int.MaxValue);
            int index = FindBook(id);
            if (index == -1) { Console.WriteLine("Запису з таким номером немає."); return; }
            PrintHeader(); PrintRow(index);
            Console.WriteLine("Порожній Enter залишає старе значення.");
            titles[index] = ReadOptionalName("Назва", titles[index]);
            authors[index] = ReadOptionalName("Автор", authors[index]);
            years[index] = ReadOptionalInt("Рік", years[index], 1500, DateTime.Today.Year);
            Console.WriteLine("Натисніть Enter, щоб лишити попередній жанр.");
            PrintCategories(true);
            Console.Write("Код жанру [" + categoryCodes[index] + "]: ");
            string catInput = (Console.ReadLine() ?? "").Trim();
            if (catInput != "" && int.TryParse(catInput, out int newCategory) && CategoryIsActive(newCategory))
            {
                categoryCodes[index] = newCategory;
                genres[index] = CategoryName(newCategory);
            }
            copies[index] = ReadOptionalInt("Кількість", copies[index], 1, 10000);
            issued[index] = ReadOptionalBool("Видана", issued[index]);
            if (issued[index])
            {
                if (issueDates[index] == default) issueDates[index] = ReadDate("Дата видачі: ");
                else
                {
                    Console.Write("Дата видачі [" + issueDates[index].ToString("dd.MM.yyyy") + "]: ");
                    string input = (Console.ReadLine() ?? "").Trim();
                    if (input != "" && DateTime.TryParseExact(input, "dd.MM.yyyy", CultureInfo.InvariantCulture,
                        DateTimeStyles.None, out DateTime d) && d <= DateTime.Today) issueDates[index] = d;
                }
            }
            else issueDates[index] = default;
            dirty = true;
            Console.WriteLine("Книгу змінено.");
        }

        static void DeleteBook()
        {
            if (!RequireAdmin()) return;
            if (count == 0) { Console.WriteLine("Книг немає."); return; }
            int id = ReadInt("Номер для видалення: ", 1, int.MaxValue);
            int index = FindBook(id);
            if (index == -1) { Console.WriteLine("Запису немає."); return; }
            PrintRow(index);
            if (!ReadYesNo("Видалити? (так/ні): ")) { Console.WriteLine("Скасовано."); return; }
            for (int i = index; i < count - 1; i++)
            {
                ids[i] = ids[i + 1];
                titles[i] = titles[i + 1];
                authors[i] = authors[i + 1];
                years[i] = years[i + 1];
                genres[i] = genres[i + 1];
                categoryCodes[i] = categoryCodes[i + 1];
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
            categoryCodes[count] = 0;
            copies[count] = 0;
            issued[count] = false;
            issueDates[count] = default;
            dirty = true;
            Console.WriteLine("Запис видалено.");
        }

        static void ShowStatistics()
        {
            if (count == 0) { Console.WriteLine("Записів поки немає."); return; }
            int total = 0;
            int overdue = 0;
            int min = copies[0], max = copies[0];
            int minId = ids[0], maxId = ids[0];
            for (int i = 0; i < count; i++)
            {
                total += copies[i];
                if (copies[i] < min) { min = copies[i]; minId = ids[i]; }
                if (copies[i] > max) { max = copies[i]; maxId = ids[i]; }
                if (issued[i] && (DateTime.Today - issueDates[i]).TotalDays > 14) overdue++;
            }
            Console.WriteLine("Записів: " + count);
            Console.WriteLine("Усього примірників: " + total);
            Console.WriteLine("Прострочених видач: " + overdue);
            Console.WriteLine("Найменше примірників: " + min + ", книга №" + minId);
            Console.WriteLine("Найбільше примірників: " + max + ", книга №" + maxId);
            Console.WriteLine("Середня кількість: " + ((double)total / count).ToString("F2"));
        }

        static int FindCategoryByName(string name)
        {
            for (int i = 0; i < catCount; i++)
                if (catNames[i].Equals(name, StringComparison.OrdinalIgnoreCase)) return i;
            return -1;
        }

        static int FindCategoryById(int id)
        {
            for (int i = 0; i < catCount; i++) if (catIds[i] == id) return i;
            return -1;
        }

        static string CategoryName(int id)
        {
            int i = FindCategoryById(id);
            return i == -1 ? "(невідома)" : catNames[i];
        }

        static bool CategoryIsActive(int id)
        {
            int i = FindCategoryById(id);
            return i >= 0 && catActive[i];
        }

        static int CountActiveCategories()
        {
            int result = 0;
            for (int i = 0; i < catCount; i++) if (catActive[i]) result++;
            return result;
        }

        static void PrintCategories(bool onlyActive)
        {
            if (catCount == 0) Console.WriteLine("Довідник порожній.");
            for (int i = 0; i < catCount; i++)
                if (!onlyActive || catActive[i])
                    Console.WriteLine(catIds[i] + ". " + catNames[i] + " — " + (catActive[i] ? "активний" : "вимкнений"));
        }

        static void AddCategory(string name)
        {
            if (catCount >= CatCapacity) { Console.WriteLine("Довідник заповнений."); return; }
            if (FindCategoryByName(name) >= 0) { Console.WriteLine("Така назва вже є."); return; }
            catIds[catCount] = nextCatId++;
            catNames[catCount] = name;
            catActive[catCount] = true;
            catCount++;
            dirty = true;
            Console.WriteLine("Жанр додано.");
        }

        static void CategoryMenu()
        {
            if (!RequireAdmin()) return;
            Console.WriteLine("1. Показати жанри");
            Console.WriteLine("2. Додати жанр");
            Console.WriteLine("3. Вимкнути жанр");
            Console.Write("Вибір: ");
            string value = Console.ReadLine() ?? "";
            if (value == "1") PrintCategories(false);
            else if (value == "2")
                AddCategory(ReadValidName("Назва жанру: "));
            else if (value == "3")
            {
                PrintCategories(false);
                int id = ReadInt("Код жанру: ", 1, 100000);
                int i = FindCategoryById(id);
                if (i == -1) Console.WriteLine("Категорії немає.");
                else
                {
                    catActive[i] = false;
                    Console.WriteLine("Жанр вимкнено. Старі книги лишаються читабельними.");
                    dirty = true;
                }
            }
            else Console.WriteLine("Такого пункту немає.");
        }

        static void AddDefaultCategories()
        {
            string[] names = { "Роман", "Драма", "Повість", "Поема", "Казка", "Наука" };
            for (int i = 0; i < names.Length; i++) AddCategory(names[i]);
        }

        static int SelectCategory()
        {
            while (true)
            {
                PrintCategories(true);
                int id = ReadInt("Код жанру: ", 1, 100000);
                if (CategoryIsActive(id)) return id;
                Console.WriteLine("Виберіть активний жанр зі списку.");
            }
        }

        static void ShowPivot()
        {
            if (catCount == 0) { Console.WriteLine("Довідник порожній."); return; }
            Console.WriteLine("1. Кількість виданих книг за місяцями");
            Console.WriteLine("2. Сума примірників за місяцями видачі");
            int mode = ReadInt("Режим: ", 1, 2);
            PrintPivot(mode);
        }

        static void PrintPivot(int mode)
        {
            int[,] grid = new int[CatCapacity, 12];
            for (int i = 0; i < count; i++)
            {
                if (!issued[i] || issueDates[i] == default) continue;
                int row = FindCategoryById(categoryCodes[i]);
                int month = issueDates[i].Month - 1;
                if (row >= 0 && month >= 0 && month < 12)
                    grid[row, month] += mode == 1 ? 1 : copies[i];
            }
            int[] columnTotals = new int[12];
            int all = 0;
            Console.Write($"{"Жанр",-17}");
            for (int month = 1; month <= 12; month++) Console.Write($"{month,5}");
            Console.WriteLine($"{"Разом",8}");
            for (int row = 0; row < catCount; row++)
            {
                Console.Write($"{catNames[row],-17}");
                int sum = 0;
                for (int col = 0; col < 12; col++)
                {
                    int value = grid[row, col];
                    Console.Write($"{value,5}");
                    sum += value;
                    columnTotals[col] += value;
                }
                all += sum;
                Console.WriteLine($"{sum,8}");
            }
            Console.Write($"{"Разом",-17}");
            int check = 0;
            for (int i = 0; i < 12; i++) { Console.Write($"{columnTotals[i],5}"); check += columnTotals[i]; }
            Console.WriteLine($"{all,8}");
            Console.WriteLine("Перевірка: сума рядків " + all + ", сума стовпців " + check);
        }

        static string Normalize(string input)
        {
            if (input == null) return "";
            string result = input.Trim();
            while (result.Contains("  ")) result = result.Replace("  ", " ");
            return result;
        }

        static string Fit(string value, int width)
        {
            if (value == null) value = "";
            if (value.Length <= width) return value.PadRight(width);
            return value.Substring(0, width - 1) + "…";
        }

        static bool LooksLikeName(string text)
        {
            int letters = 0;
            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                if (char.IsLetter(c)) letters++;
                else if (c != ' ' && c != '-' && c != '\'') return false;
            }
            return letters >= 2;
        }

        static string ReadValidName(string prompt)
        {
            while (true)
            {
                string text = ReadText(prompt);
                if (LooksLikeName(text)) return text;
                Console.WriteLine("Дозволено літери, пробіли, дефіси й апострофи. Щонайменше дві літери.");
            }
        }

        static string ReadOptionalName(string prompt, string current)
        {
            while (true)
            {
                string text = ReadOptional(prompt, current);
                if (LooksLikeName(text)) return text;
                Console.WriteLine("Неприпустимі символи в назві.");
            }
        }

        static bool TextMatches(string text, string query, bool starts)
        {
            text = Normalize(text);
            query = Normalize(query);
            if (starts) return text.StartsWith(query, StringComparison.OrdinalIgnoreCase);
            return text.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        static int PasswordHash(string password)
        {
            int hash = 7;
            unchecked
            {
                for (int i = 0; i < password.Length; i++) hash = hash * 31 + password[i];
            }
            return hash;
        }

        static void AddFirstAdmin()
        {
            if (userCount > 0) return;
            userIds[0] = nextUserId++;
            logins[0] = "admin";
            hashes[0] = PasswordHash("admin123");
            fullNames[0] = "Адміністратор";
            roles[0] = "адміністратор";
            userActive[0] = true;
            userCount = 1;
            Console.WriteLine("Створено першого адміністратора: admin / admin123");
        }

        static void ShowEncoding()
        {
            string text = ReadText("Текст для перевірки UTF-8: ");
            Console.WriteLine($"{"Символ",10} {"Код Unicode",14} {"Байти UTF-8",14}");
            int i = 0;
            while (i < text.Length)
            {
                string symbol = text.Substring(i, 1);
                int code = text[i];
                if (i + 1 < text.Length && char.IsSurrogatePair(text[i], text[i + 1]))
                {
                    symbol = text.Substring(i, 2);
                    code = char.ConvertToUtf32(text[i], text[i + 1]);
                    i++;
                }
                Console.WriteLine($"{symbol,10} {code,14} {Encoding.UTF8.GetByteCount(symbol),14}");
                i++;
            }
            Console.WriteLine("Символів (UTF-16): " + text.Length);
            Console.WriteLine("Байтів UTF-8: " + Encoding.UTF8.GetByteCount(text));
        }

        static string ReadPassword(string prompt)
        {
            Console.Write(prompt);
            StringBuilder text = new StringBuilder();
            while (true)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.Enter) { Console.WriteLine(); return text.ToString(); }
                if (key.Key == ConsoleKey.Backspace)
                {
                    if (text.Length > 0) { text.Length--; Console.Write("\b \b"); }
                }
                else if (!char.IsControl(key.KeyChar)) { text.Append(key.KeyChar); Console.Write("*"); }
            }
        }

        static int Authenticate()
        {
            while (true)
            {
                Console.WriteLine("1. Увійти");
                Console.WriteLine("2. Зареєструватися");
                Console.WriteLine("0. Завершити");
                Console.Write("Вибір: ");
                string choice = Console.ReadLine() ?? "";
                if (choice == "0") return -1;
                if (choice == "2") { Register(); continue; }
                if (choice != "1") { Console.WriteLine("Невірний пункт."); continue; }
                string login = ReadText("Логін: ");
                string password = ReadPassword("Пароль: ");
                for (int i = 0; i < userCount; i++)
                {
                    if (userActive[i] && logins[i].Equals(login, StringComparison.OrdinalIgnoreCase)
                        && hashes[i] == PasswordHash(password))
                    {
                        Console.WriteLine("Вхід виконано. Вітаємо, " + fullNames[i]);
                        return i;
                    }
                }
                Console.WriteLine("Неправильний логін або пароль.");
            }
        }

        static void Register()
        {
            if (userCount >= UserCapacity) { Console.WriteLine("Користувачів забагато."); return; }
            string login;
            while (true)
            {
                login = ReadText("Новий логін: ");
                if (login.Length < 3 || login.Length > 20) { Console.WriteLine("Від 3 до 20 символів."); continue; }
                bool exists = false;
                for (int i = 0; i < userCount; i++)
                    if (logins[i].Equals(login, StringComparison.OrdinalIgnoreCase)) exists = true;
                if (!exists) break;
                Console.WriteLine("Такий логін уже існує.");
            }
            string name = ReadText("Прізвище та ім'я: ");
            string password;
            while (true)
            {
                password = ReadPassword("Пароль (не менше 4 символів): ");
                if (password.Length >= 4) break;
                Console.WriteLine("Пароль закороткий.");
            }
            userIds[userCount] = nextUserId++;
            logins[userCount] = login;
            hashes[userCount] = PasswordHash(password);
            fullNames[userCount] = name;
            roles[userCount] = "користувач";
            userActive[userCount] = true;
            userCount++;
            dirty = true;
            Console.WriteLine("Користувача зареєстровано. Увійдіть під своїм логіном.");
        }

        static void ChangePassword()
        {
            if (currentUser < 0) return;
            string oldPassword = ReadPassword("Поточний пароль: ");
            if (hashes[currentUser] != PasswordHash(oldPassword))
            {
                Console.WriteLine("Неправильний пароль.");
                return;
            }
            string newPassword = ReadPassword("Новий пароль: ");
            if (newPassword.Length < 4) { Console.WriteLine("Пароль має містити хоча б 4 символи."); return; }
            string repeat = ReadPassword("Повторіть пароль: ");
            if (newPassword != repeat) { Console.WriteLine("Паролі не збігаються."); return; }
            hashes[currentUser] = PasswordHash(newPassword);
            dirty = true;
            Console.WriteLine("Пароль змінено.");
        }

        static string PathTo(string name)
        {
            return Path.Combine(AppContext.BaseDirectory, name);
        }

        static string BookToLine(int i)
        {
            return ids[i] + ";" + titles[i] + ";" + authors[i] + ";" + years[i]
                + ";" + categoryCodes[i] + ";" + copies[i] + ";" + issued[i]
                + ";" + issueDates[i].ToString("dd.MM.yyyy") + ";"
                + copies[i].ToString("F2", CultureInfo.InvariantCulture);
        }

        static bool SaveAll()
        {
            if (!RequireAdmin()) return false;
            try
            {
                string[] books = new string[count];
                for (int i = 0; i < count; i++) books[i] = BookToLine(i);
                File.WriteAllLines(PathTo("books.txt"), books, Encoding.UTF8);
                string[] categories = new string[catCount];
                for (int i = 0; i < catCount; i++)
                    categories[i] = catIds[i] + ";" + catNames[i] + ";" + catActive[i];
                File.WriteAllLines(PathTo("categories.txt"), categories, Encoding.UTF8);
                string[] users = new string[userCount];
                for (int i = 0; i < userCount; i++)
                    users[i] = userIds[i] + ";" + logins[i] + ";" + hashes[i] + ";" + fullNames[i]
                        + ";" + roles[i] + ";" + userActive[i];
                File.WriteAllLines(PathTo("users.txt"), users, Encoding.UTF8);
                dirty = false;
                Console.WriteLine("Дані збережено у " + AppContext.BaseDirectory);
                return true;
            }
            catch (UnauthorizedAccessException) { Console.WriteLine("Немає прав для запису."); return false; }
            catch (DirectoryNotFoundException) { Console.WriteLine("Папку не знайдено."); return false; }
            catch (IOException e) { Console.WriteLine("Помилка запису: " + e.Message); return false; }
        }

        static void LoadAll()
        {
            if (File.Exists(PathTo("categories.txt")))
            {
                catCount = 0;
                string[] lines = File.ReadAllLines(PathTo("categories.txt"), Encoding.UTF8);
                for (int i = 0; i < lines.Length && catCount < CatCapacity; i++)
                {
                    string[] fields = lines[i].Split(';');
                    if (fields.Length != 3 || !int.TryParse(fields[0], out int id)
                        || !bool.TryParse(fields[2], out bool active)) continue;
                    catIds[catCount] = id;
                    catNames[catCount] = fields[1];
                    catActive[catCount] = active;
                    catCount++;
                    if (id >= nextCatId) nextCatId = id + 1;
                }
            }
            if (File.Exists(PathTo("users.txt")))
            {
                userCount = 0;
                string[] lines = File.ReadAllLines(PathTo("users.txt"), Encoding.UTF8);
                for (int i = 0; i < lines.Length && userCount < UserCapacity; i++)
                {
                    string[] fields = lines[i].Split(';');
                    if (fields.Length != 6 || !int.TryParse(fields[0], out int id)
                        || !int.TryParse(fields[2], out int hash)
                        || !bool.TryParse(fields[5], out bool active)) continue;
                    userIds[userCount] = id;
                    logins[userCount] = fields[1];
                    hashes[userCount] = hash;
                    fullNames[userCount] = fields[3];
                    roles[userCount] = fields[4];
                    userActive[userCount] = active;
                    userCount++;
                    if (id >= nextUserId) nextUserId = id + 1;
                }
            }
            string path = PathTo("books.txt");
            if (!File.Exists(path)) { Console.WriteLine("Файлу книг ще немає."); return; }
            count = 0;
            string[] bookLines = File.ReadAllLines(path, Encoding.UTF8);
            for (int i = 0; i < bookLines.Length && count < Capacity; i++)
            {
                if (bookLines[i].Trim() == "") continue;
                string[] fields = bookLines[i].Split(';');
                if (fields.Length != 9 || !int.TryParse(fields[0], out int id)
                    || !int.TryParse(fields[3], out int year)
                    || !int.TryParse(fields[4], out int cat)
                    || !int.TryParse(fields[5], out int amount)
                    || !bool.TryParse(fields[6], out bool isIssued)
                    || !DateTime.TryParseExact(fields[7], "dd.MM.yyyy", CultureInfo.InvariantCulture,
                        DateTimeStyles.None, out DateTime date)) continue;
                if (id <= 0 || year < 1500 || amount <= 0) continue;
                ids[count] = id;
                titles[count] = fields[1];
                authors[count] = fields[2];
                years[count] = year;
                categoryCodes[count] = cat;
                genres[count] = CategoryName(cat);
                copies[count] = amount;
                issued[count] = isIssued;
                issueDates[count] = isIssued ? date : default;
                count++;
                if (id >= nextId) nextId = id + 1;
            }
            dirty = false;
            Console.WriteLine("Завантажено книг: " + count);
        }

        const char Separator = ';';
        static string Escape(string value)
        {
            if (value == null) return "";
            if (value.IndexOf(Separator) == -1 && !value.Contains("\"") && !value.Contains("\n")) return value;
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        static void CsvMenu()
        {
            Console.WriteLine("1 — Експорт CSV");
            Console.WriteLine("2 — Імпорт CSV");
            Console.Write("Вибір: ");
            string choice = Console.ReadLine() ?? "";
            if (choice == "1") ExportCsv();
            else if (choice == "2") ImportCsv();
            else Console.WriteLine("Невірний вибір.");
        }

        static void ExportCsv()
        {
            try
            {
                string[] lines = new string[count + 1];
                lines[0] = "Номер;Назва;Автор;Рік;Код жанру;Примірники;Видана;Дата";
                for (int i = 0; i < count; i++)
                    lines[i + 1] = ids[i] + ";" + Escape(titles[i]) + ";" + Escape(authors[i])
                        + ";" + years[i] + ";" + categoryCodes[i] + ";" + copies[i]
                        + ";" + issued[i] + ";" + (issued[i] ? issueDates[i].ToString("dd.MM.yyyy") : "");
                File.WriteAllLines(PathTo("books.csv"), lines, Encoding.UTF8);
                Console.WriteLine("Експортовано: " + count + ". Файл: " + PathTo("books.csv"));
            }
            catch (UnauthorizedAccessException) { Console.WriteLine("Недостатньо прав для CSV."); }
            catch (DirectoryNotFoundException) { Console.WriteLine("Каталог для CSV відсутній."); }
            catch (IOException e) { Console.WriteLine("Помилка експорту: " + e.Message); }
        }

        static int SplitCsv(string line, string[] fields)
        {
            int n = 0;
            bool quoted = false;
            StringBuilder value = new StringBuilder();
            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                if (c == '"')
                {
                    if (quoted && i + 1 < line.Length && line[i + 1] == '"') { value.Append('"'); i++; }
                    else quoted = !quoted;
                }
                else if (c == Separator && !quoted)
                {
                    if (n >= fields.Length) return -1;
                    fields[n++] = value.ToString();
                    value.Clear();
                }
                else value.Append(c);
            }
            if (quoted || n >= fields.Length) return -1;
            fields[n++] = value.ToString();
            return n;
        }

        static void ImportCsv()
        {
            if (!RequireAdmin()) return;
            string path = PathTo("books.csv");
            Console.WriteLine("1 — додати записи, 2 — замінити всі");
            int mode = ReadInt("Режим: ", 1, 2);
            try
            {
                string[] lines = File.ReadAllLines(path, Encoding.UTF8);
                if (mode == 2) count = 0;
                int read = 0, accepted = 0, rejected = 0, overflow = 0;
                for (int i = 0; i < lines.Length; i++)
                {
                    if (lines[i].Trim() == "") continue;
                    string[] fields = new string[12];
                    int length = SplitCsv(lines[i], fields);
                    if (i == 0 && length > 0 && !int.TryParse(fields[0], out int firstId)) continue;
                    read++;
                    if (length != 8)
                    {
                        Console.WriteLine("Рядок " + (i + 1) + ": неправильна кількість полів.");
                        rejected++;
                        continue;
                    }
                    if (!int.TryParse(fields[0], out int id) || !int.TryParse(fields[3], out int year)
                        || !int.TryParse(fields[4], out int cat)
                        || !int.TryParse(fields[5], out int amount) || !bool.TryParse(fields[6], out bool isIssued)
                        || year < 1500 || year > DateTime.Today.Year || amount < 1 || amount > 10000
                        || fields[1].Trim().Length == 0 || fields[2].Trim().Length == 0
                        || FindCategoryById(cat) == -1)
                    {
                        Console.WriteLine("Рядок " + (i + 1) + ": некоректні дані.");
                        rejected++;
                        continue;
                    }
                    DateTime date = default;
                    if (isIssued && (!DateTime.TryParseExact(fields[7], "dd.MM.yyyy", CultureInfo.InvariantCulture,
                        DateTimeStyles.None, out date) || date > DateTime.Today))
                    {
                        Console.WriteLine("Рядок " + (i + 1) + ": неправильна дата.");
                        rejected++;
                        continue;
                    }
                    if (count >= Capacity) { overflow++; rejected++; continue; }
                    int newId = id;
                    if (mode == 1 && FindBook(id) != -1) newId = nextId;
                    if (newId >= nextId) nextId = newId + 1;
                    ids[count] = newId;
                    titles[count] = fields[1];
                    authors[count] = fields[2];
                    years[count] = year;
                    categoryCodes[count] = cat;
                    genres[count] = CategoryName(cat);
                    copies[count] = amount;
                    issued[count] = isIssued;
                    issueDates[count] = date;
                    count++;
                    accepted++;
                }
                if (accepted > 0) dirty = true;
                Console.WriteLine("Прочитано: " + read + ", прийнято: " + accepted + ", відкинуто: " + rejected);
                if (overflow > 0) Console.WriteLine("Не вмістилося: " + overflow);
            }
            catch (FileNotFoundException) { Console.WriteLine("Файл CSV не знайдено."); }
            catch (DirectoryNotFoundException) { Console.WriteLine("Каталог CSV відсутній."); }
            catch (UnauthorizedAccessException) { Console.WriteLine("Немає дозволу читати CSV."); }
            catch (IOException e) { Console.WriteLine("Помилка читання CSV: " + e.Message); }
        }

        static bool CheckArrays()
        {
            if (count < 0 || count > Capacity) return false;
            for (int i = 0; i < count; i++)
            {
                if (ids[i] <= 0 || string.IsNullOrWhiteSpace(titles[i]) || string.IsNullOrWhiteSpace(authors[i])
                    || copies[i] <= 0 || years[i] < 1500 || years[i] > DateTime.Today.Year) return false;
                if (issued[i] && (issueDates[i] == default || issueDates[i] > DateTime.Today)) return false;
                for (int j = 0; j < i; j++) if (ids[i] == ids[j]) return false;
            }
            return true;
        }

        static void SelfCheck()
        {
            Console.WriteLine("Перевірка паралельних масивів: " + (CheckArrays() ? "OK" : "Є помилки"));
            Console.WriteLine("Книг: " + count + " / " + Capacity);
            Console.WriteLine("Жанрів: " + catCount + " / " + CatCapacity);
            Console.WriteLine("Користувачів: " + userCount + " / " + UserCapacity);
            int sum = 0;
            for (int i = 0; i < count; i++) sum += copies[i];
            Console.WriteLine("Примірників: " + sum);
            Console.WriteLine("Контроль пошуку та підсумку: " + (TestFindAndTotal() ? "OK" : "Помилка"));
        }

        static bool TestFindAndTotal()
        {
            int total = 0;
            for (int i = 0; i < count; i++)
            {
                if (FindBook(ids[i]) != i) return false;
                if (FindCategoryById(categoryCodes[i]) == -1) return false;
                if (genres[i] != CategoryName(categoryCodes[i])) return false;
                if (!issued[i] && issueDates[i] != default) return false;
                total += copies[i];
            }
            return total >= count && count <= Capacity;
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
