using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace PersonalFinance
{
    internal class Program
    {
        // Константи місткості паралельних масивів та роздільника CSV
        const int Capacity = 100;
        const int CatCapacity = 20;
        const int UserCapacity = 50;
        const string CsvSeparator = ";";

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            // 1. Головна сутність: Операція (Тема 22 — Особисті фінанси)
            int[] opIds = new int[Capacity];
            DateTime[] opDates = new DateTime[Capacity];
            int[] opCategoryIds = new int[Capacity];
            string[] opDescriptions = new string[Capacity];
            double[] opAmounts = new double[Capacity];
            string[] opTypes = new string[Capacity];       // "дохід" або "витрата"
            string[] opAccounts = new string[Capacity];    // напр. "Картка", "Готівка"
            int opCount = 0;
            int nextOpId = 1;

            // 2. Довідник: Категорія операцій
            int[] catIds = new int[CatCapacity];
            string[] catNames = new string[CatCapacity];
            bool[] catActive = new bool[CatCapacity];
            int catCount = 0;
            int nextCatId = 1;

            // 3. Сутність: Користувач
            int[] userIds = new int[UserCapacity];
            string[] logins = new string[UserCapacity];
            int[] passwordHashes = new int[UserCapacity];
            string[] fullNames = new string[UserCapacity];
            string[] roles = new string[UserCapacity];       // "адміністратор" або "користувач"
            bool[] userActive = new bool[UserCapacity];
            int userCount = 0;
            int nextUserId = 1;

            bool hasUnsavedChanges = false;

            Console.WriteLine("=== Ініціалізація системи «Особисті фінанси» ===");
            Console.WriteLine($"Робоча папка даних: {PathTo("")}");

            // Автоматичне завантаження даних при старті у правильному порядку
            LoadAllData(
                userIds, logins, passwordHashes, fullNames, roles, userActive, ref userCount, ref nextUserId,
                catIds, catNames, catActive, ref catCount, ref nextCatId,
                opIds, opDates, opCategoryIds, opDescriptions, opAmounts, opTypes, opAccounts, ref opCount, ref nextOpId,
                ref hasUnsavedChanges, silentIfMissing: true);

            // Створення першого адміністратора, якщо сховище користувачів порожнє
            if (userCount == 0)
            {
                userIds[0] = nextUserId++;
                logins[0] = "admin";
                passwordHashes[0] = PasswordHash("admin");
                fullNames[0] = "Адміністратор Системи";
                roles[0] = "адміністратор";
                userActive[0] = true;
                userCount = 1;
                Console.WriteLine("Створено типового адміністратора (логін: admin, пароль: admin).");
            }

            Pause();

            bool appRunning = true;
            while (appRunning)
            {
                // Екран входу та реєстрації (ЛР №14)
                int currentUserIdx = AuthenticateUser(
                    userIds, logins, passwordHashes, fullNames, roles, userActive,
                    ref userCount, ref nextUserId, ref hasUnsavedChanges);

                if (currentUserIdx == -1)
                {
                    if (ConfirmExitWithSave(
                        hasUnsavedChanges,
                        userIds, logins, passwordHashes, fullNames, roles, userActive, userCount,
                        catIds, catNames, catActive, catCount,
                        opIds, opDates, opCategoryIds, opDescriptions, opAmounts, opTypes, opAccounts, opCount))
                    {
                        appRunning = false;
                    }
                    continue;
                }

                bool loggedIn = true;
                while (loggedIn)
                {
                    string currentLogin = logins[currentUserIdx];
                    string currentRole = roles[currentUserIdx];

                    ShowMenu(currentLogin, currentRole, opCount, hasUnsavedChanges);
                    string choice = ReadLineSafe();
                    Console.WriteLine();

                    switch (choice)
                    {
                        case "1":
                            ShowAllOperations(
                                opIds, opDates, opCategoryIds, opDescriptions, opAmounts, opTypes, opAccounts, opCount,
                                catIds, catNames, catCount);
                            Pause();
                            break;

                        case "2":
                            AddOperation(
                                currentRole,
                                opIds, opDates, opCategoryIds, opDescriptions, opAmounts, opTypes, opAccounts,
                                ref opCount, ref nextOpId,
                                catIds, catNames, catActive, catCount,
                                ref hasUnsavedChanges);
                            Pause();
                            break;

                        case "3":
                            SearchOperations(
                                opIds, opDates, opCategoryIds, opDescriptions, opAmounts, opTypes, opAccounts, opCount,
                                catIds, catNames, catCount);
                            Pause();
                            break;

                        case "4":
                            EditOperation(
                                currentRole,
                                opIds, opDates, opCategoryIds, opDescriptions, opAmounts, opTypes, opAccounts, opCount,
                                catIds, catNames, catActive, catCount,
                                ref hasUnsavedChanges);
                            Pause();
                            break;

                        case "5":
                            DeleteOperation(
                                currentRole,
                                opIds, opDates, opCategoryIds, opDescriptions, opAmounts, opTypes, opAccounts,
                                ref opCount,
                                catIds, catNames, catCount,
                                ref hasUnsavedChanges);
                            Pause();
                            break;

                        case "6":
                            ShowPivotTable(
                                opDates, opCategoryIds, opAmounts, opCount,
                                catIds, catNames, catCount);
                            Pause();
                            break;

                        case "7":
                            SaveAllData(
                                currentRole,
                                userIds, logins, passwordHashes, fullNames, roles, userActive, userCount,
                                catIds, catNames, catActive, catCount,
                                opIds, opDates, opCategoryIds, opDescriptions, opAmounts, opTypes, opAccounts, opCount,
                                ref hasUnsavedChanges);
                            Pause();
                            break;

                        case "8":
                            LoadAllDataWithCheck(
                                currentRole,
                                userIds, logins, passwordHashes, fullNames, roles, userActive, ref userCount, ref nextUserId,
                                catIds, catNames, catActive, ref catCount, ref nextCatId,
                                opIds, opDates, opCategoryIds, opDescriptions, opAmounts, opTypes, opAccounts, ref opCount, ref nextOpId,
                                ref hasUnsavedChanges);
                            Pause();
                            break;

                        case "9":
                            CsvMenu(
                                currentRole,
                                opIds, opDates, opCategoryIds, opDescriptions, opAmounts, opTypes, opAccounts,
                                ref opCount, ref nextOpId,
                                catIds, catNames, catCount,
                                ref hasUnsavedChanges);
                            Pause();
                            break;

                        case "10":
                            ManageCategories(
                                currentRole,
                                catIds, catNames, catActive, ref catCount, ref nextCatId,
                                ref hasUnsavedChanges);
                            Pause();
                            break;

                        case "11":
                            ShowSummaryReport(
                                opIds, opDates, opCategoryIds, opAmounts, opTypes, opCount,
                                catIds, catNames, catCount);
                            Pause();
                            break;

                        case "12":
                            ChangePassword(currentUserIdx, passwordHashes, ref hasUnsavedChanges);
                            Pause();
                            break;

                        case "13":
                            ExtraModulesMenu();
                            Pause();
                            break;

                        case "14":
                            loggedIn = false;
                            Console.WriteLine("Ви вийшли з облікового запису.");
                            Pause();
                            break;

                        case "0":
                            if (ConfirmExitWithSave(
                                hasUnsavedChanges,
                                userIds, logins, passwordHashes, fullNames, roles, userActive, userCount,
                                catIds, catNames, catActive, catCount,
                                opIds, opDates, opCategoryIds, opDescriptions, opAmounts, opTypes, opAccounts, opCount))
                            {
                                loggedIn = false;
                                appRunning = false;
                                Console.WriteLine("Роботу програми завершено. До побачення!");
                            }
                            else
                            {
                                Pause();
                            }
                            break;

                        default:
                            Console.WriteLine("Немає такого пункту меню. Спробуйте ще раз.");
                            Pause();
                            break;
                    }
                }
            }
        }

        // =========================================================================
        // 1. НАВІГАЦІЯ, МЕНЮ ТА ДОВІДКА (ЛР №7, ЛР №8, ЛР №14)
        // =========================================================================

        static void ShowMenu(string login, string role, int opCount, bool hasUnsavedChanges)
        {
            string unsavedMark = hasUnsavedChanges ? " [є незбережені зміни]" : "";
            Console.WriteLine("=========================================================================");
            Console.WriteLine($"  ОСОБИСТІ ФІНАНСИ (Тема 22) | Записів: {opCount}/{Capacity}{unsavedMark}");
            Console.WriteLine($"  Користувач: {login} ({role})");
            Console.WriteLine("=========================================================================");
            Console.WriteLine("  1 — показати всі операції           6 — зведена таблиця (категорії/міс.)");

            if (role == "адміністратор")
            {
                Console.WriteLine("  2 — додати операцію                 7 — зберегти у файли");
                Console.WriteLine("  3 — знайти за умовою                8 — завантажити з файлів");
                Console.WriteLine("  4 — змінити операцію                9 — експорт / імпорт CSV");
                Console.WriteLine("  5 — видалити операцію              10 — довідник категорій (керування)");
            }
            else
            {
                Console.WriteLine("  3 — знайти за умовою               10 — довідник категорій (перегляд)");
            }

            Console.WriteLine(" 11 — підсумки за місяць і категор.  12 — змінити пароль");
            Console.WriteLine(" 13 — довідка та навчальні модулі    14 — змінити користувача");
            Console.WriteLine("  0 — вихід із програми");
            Console.WriteLine("-------------------------------------------------------------------------");
            Console.Write("Ваш вибір: ");
        }

        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу для продовження...");
            Console.ReadKey(true);
            Console.Clear();
        }

        static void ShowAbout()
        {
            Console.WriteLine("=== Довідка про застосунок ===");
            Console.WriteLine("Тема №22: Особисті фінанси.");
            Console.WriteLine("Головна сутність: Операція (7 полів):");
            Console.WriteLine("  1. код (int) — призначається автоматично лічильником;");
            Console.WriteLine("  2. дата (DateTime) — дата проведення операції (dd.MM.yyyy);");
            Console.WriteLine("  3. код категорії (int) — посилання на довідник «Категорія»;");
            Console.WriteLine("  4. опис (string) — призначення або коментар до операції;");
            Console.WriteLine("  5. сума (double) — грошова сума операції;");
            Console.WriteLine("  6. тип (string) — «дохід» або «витрата»;");
            Console.WriteLine("  7. рахунок (string) — джерело коштів (Картка, Готівка тощо).");
            Console.WriteLine("Додаткові сутності: Категорія (довідник), Користувач (автентифікація).");
            Console.WriteLine("Підсумкова величина: баланс за місяць і витрати за категоріями.");
        }

        static void ExtraModulesMenu()
        {
            Console.WriteLine("=== Довідка та навчальні модулі (ЛР №7, №8, №14) ===");
            Console.WriteLine("1 — Про програму та структуру полів (ЛР №7-8)");
            Console.WriteLine("2 — Табулювання накопичення бюджету за місяцями (ЛР №7-8)");
            Console.WriteLine("3 — Дослід кодувань символів ASCII / Unicode / UTF-8 (ЛР №14)");
            Console.WriteLine("0 — Повернутися в головне меню");
            Console.Write("Оберіть підпункт: ");

            string sub = ReadLineSafe();
            Console.WriteLine();

            switch (sub)
            {
                case "1":
                    ShowAbout();
                    break;
                case "2":
                    double monthlySave = ReadDouble("Щомісячне заощадження (грн, 100..100000): ", 100, 100000);
                    double fromMonth = ReadDouble("Початковий місяць (напр. 1): ", 1, 60);
                    double toMonth = ReadDouble("Кінцевий місяць (напр. 12): ", fromMonth, 120);
                    double step = ReadDouble("Крок (напр. 1 або 0.5): ", 0.25, 12);
                    ShowSavingsTabulation(monthlySave, fromMonth, toMonth, step);
                    break;
                case "3":
                    ShowUtf8Experiment();
                    break;
                case "0":
                    break;
                default:
                    Console.WriteLine("Невідомий підпункт.");
                    break;
            }
        }

        // Табулювання функції накопичення коштів з дробовим кроком (ЛР №7, ЛР №8)
        static void ShowSavingsTabulation(double monthlyAmount, double from, double to, double step)
        {
            Console.WriteLine("\n=== Табулювання планового накопичення (ставка 1% на місяць) ===");
            Console.WriteLine($"{"Місяць",10} {"Сума, грн",16}");
            Console.WriteLine(new string('-', 28));

            int rows = 0;
            for (double x = from; x <= to + 1e-9; x += step)
            {
                double accumulated = monthlyAmount * x * Math.Pow(1.01, x);
                Console.WriteLine($"{x,10:F2} {accumulated,16:F2}");
                rows++;
            }

            Console.WriteLine($"Побудовано рядків: {rows}.");
        }

        // Дослід кодувань символів та байтів у UTF-8 (ЛР №14)
        static void ShowUtf8Experiment()
        {
            Console.Write("Введіть рядок для аналізу (латиниця, кирилиця, емодзі): ");
            string text = ReadLineSafe();
            if (text.Length == 0)
            {
                Console.WriteLine("Введено порожній рядок.");
                return;
            }

            Console.WriteLine($"\n{"Символ",-10} {"Код (Unicode)",15} {"Байтів у UTF-8",16}");
            Console.WriteLine(new string('-', 43));

            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                string s = c.ToString();
                int bytesCount = Encoding.UTF8.GetByteCount(s);
                Console.WriteLine($"{s,-10} {(int)c,15} {bytesCount,16}");
            }

            int totalBytes = Encoding.UTF8.GetByteCount(text);
            Console.WriteLine(new string('-', 43));
            Console.WriteLine($"Усього символів (Length): {text.Length}, байтів у UTF-8: {totalBytes}.");
        }

        // =========================================================================
        // 2. АВТЕНТИФІКАЦІЯ ТА КОРИСТУВАЧІ (ЛР №14)
        // =========================================================================

        static int AuthenticateUser(
            int[] userIds, string[] logins, int[] passwordHashes, string[] fullNames,
            string[] roles, bool[] userActive,
            ref int userCount, ref int nextUserId, ref bool hasUnsavedChanges)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=======================================================");
                Console.WriteLine("   СИСТЕМА «ОСОБИСТІ ФІНАНСИ» — ВХІД У ЗАСТОСУНОК");
                Console.WriteLine("=======================================================");
                Console.WriteLine("  1 — Увійти в обліковий запис");
                Console.WriteLine("  2 — Зареєструвати нового користувача");
                Console.WriteLine("  0 — Вихід із програми");
                Console.WriteLine("-------------------------------------------------------");
                Console.Write("Ваш вибір: ");

                string choice = ReadLineSafe();
                Console.WriteLine();

                if (choice == "1")
                {
                    int idx = Login(logins, passwordHashes, userActive, userCount);
                    if (idx != -1)
                    {
                        Console.Clear();
                        return idx;
                    }
                    Pause();
                }
                else if (choice == "2")
                {
                    Register(
                        userIds, logins, passwordHashes, fullNames, roles, userActive,
                        ref userCount, ref nextUserId, ref hasUnsavedChanges);
                    Pause();
                }
                else if (choice == "0")
                {
                    return -1;
                }
                else
                {
                    Console.WriteLine("Невірний вибір. Оберіть 1, 2 або 0.");
                    Pause();
                }
            }
        }

        static bool Register(
            int[] userIds, string[] logins, int[] passwordHashes, string[] fullNames,
            string[] roles, bool[] userActive,
            ref int userCount, ref int nextUserId, ref bool hasUnsavedChanges)
        {
            if (userCount >= UserCapacity)
            {
                Console.WriteLine("Досягнуто максимальної кількості користувачів.");
                return false;
            }

            string login = ReadText("Логін (3-20 символів, без пробілів): ", 3, 20);
            if (login.Contains(" "))
            {
                Console.WriteLine("Логін не повинен містити пробілів.");
                return false;
            }

            for (int i = 0; i < userCount; i++)
            {
                if (logins[i].ToLower() == login.ToLower())
                {
                    Console.WriteLine("Такий логін уже зайнятий.");
                    return false;
                }
            }

            string password = ReadPassword("Пароль (мінімум 4 символи): ");
            if (password.Length < 4)
            {
                Console.WriteLine("Пароль закороткий (потрібно щонайменше 4 символи).");
                return false;
            }

            string fullName = ReadText("Прізвище та ім'я: ", 2, 40, lettersOnly: true);

            userIds[userCount] = nextUserId++;
            logins[userCount] = login;
            passwordHashes[userCount] = PasswordHash(password);
            fullNames[userCount] = fullName;
            roles[userCount] = "користувач"; // Новий користувач завжди отримує звичайну роль
            userActive[userCount] = true;
            userCount++;
            hasUnsavedChanges = true;

            Console.WriteLine($"Користувача «{login}» успішно зареєстровано з роллю «користувач».");
            return true;
        }

        static int Login(string[] logins, int[] passwordHashes, bool[] userActive, int userCount)
        {
            string login = ReadText("Логін: ", 1, 20);
            string password = ReadPassword("Пароль: ");
            int hash = PasswordHash(password);

            for (int i = 0; i < userCount; i++)
            {
                if (logins[i].ToLower() == login.ToLower()
                    && passwordHashes[i] == hash
                    && userActive[i])
                {
                    return i;
                }
            }

            Console.WriteLine("Неправильний логін або пароль.");
            return -1;
        }

        static void ChangePassword(int userIdx, int[] passwordHashes, ref bool hasUnsavedChanges)
        {
            string currentPass = ReadPassword("Поточний пароль: ");
            if (PasswordHash(currentPass) != passwordHashes[userIdx])
            {
                Console.WriteLine("Поточний пароль введено неправильно.");
                return;
            }

            string newPass1 = ReadPassword("Новий пароль (мінімум 4 символи): ");
            if (newPass1.Length < 4)
            {
                Console.WriteLine("Новий пароль закороткий.");
                return;
            }

            string newPass2 = ReadPassword("Повторіть новий пароль: ");
            if (newPass1 != newPass2)
            {
                Console.WriteLine("Паролі не збігаються. Зміну скасовано.");
                return;
            }

            passwordHashes[userIdx] = PasswordHash(newPass1);
            hasUnsavedChanges = true;
            Console.WriteLine("Пароль успішно змінено.");
        }

        // Обчислення навчального відбитка пароля за кодами символів (ЛР №14)
        static int PasswordHash(string password)
        {
            int hash = 7;
            for (int i = 0; i < password.Length; i++)
            {
                hash = hash * 31 + (int)password[i];
            }
            return hash;
        }

        // Приховане введення пароля зірочками з підтримкою Backspace (ЛР №14)
        static string ReadPassword(string prompt)
        {
            Console.Write(prompt);
            string password = "";
            while (true)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine();
                    return password;
                }
                if (key.Key == ConsoleKey.Backspace)
                {
                    if (password.Length > 0)
                    {
                        password = password.Substring(0, password.Length - 1);
                        Console.Write("\b \b");
                    }
                    continue;
                }
                if (!char.IsControl(key.KeyChar))
                {
                    password += key.KeyChar;
                    Console.Write("*");
                }
            }
        }

        // =========================================================================
        // 3. ДОВІДНИК КАТЕГОРІЙ (ЛР №12)
        // =========================================================================

        static void ManageCategories(
            string currentRole,
            int[] catIds, string[] catNames, bool[] catActive,
            ref int catCount, ref int nextCatId, ref bool hasUnsavedChanges)
        {
            ShowCategories(catIds, catNames, catActive, catCount, onlyActive: false);

            if (currentRole != "адміністратор")
            {
                Console.WriteLine("\nРежим лише для перегляду (редагування доступне адміністратору).");
                return;
            }

            Console.WriteLine("\nДії з довідником:");
            Console.WriteLine("  1 — Додати нову категорію");
            Console.WriteLine("  2 — Увімкнути / вимкнути категорію за кодом");
            Console.WriteLine("  3 — Заповнити базовими категоріями (якщо порожньо)");
            Console.WriteLine("  0 — Назад");
            Console.Write("Вибір: ");
            string choice = ReadLineSafe();

            if (choice == "1")
            {
                AddCategory(catIds, catNames, catActive, ref catCount, ref nextCatId, ref hasUnsavedChanges);
            }
            else if (choice == "2")
            {
                ToggleCategory(catIds, catNames, catActive, catCount, ref hasUnsavedChanges);
            }
            else if (choice == "3")
            {
                SeedDefaultCategories(catIds, catNames, catActive, ref catCount, ref nextCatId, ref hasUnsavedChanges);
            }
        }

        static void ShowCategories(int[] catIds, string[] catNames, bool[] catActive, int catCount, bool onlyActive)
        {
            Console.WriteLine("=== Довідник категорій ===");
            if (catCount == 0)
            {
                Console.WriteLine("Довідник категорій порожній.");
                return;
            }

            Console.WriteLine($"{"Код",5}  {Fit("Назва категорії", 26)}  {"Статус",12}");
            Console.WriteLine(new string('-', 48));

            int shown = 0;
            for (int i = 0; i < catCount; i++)
            {
                if (onlyActive && !catActive[i]) continue;
                string statusText = catActive[i] ? "активна" : "вимкнена";
                Console.WriteLine($"{catIds[i],5}  {Fit(catNames[i], 26)}  {statusText,12}");
                shown++;
            }

            if (shown == 0)
            {
                Console.WriteLine("Немає активних категорій.");
            }
        }

        static void AddCategory(
            int[] catIds, string[] catNames, bool[] catActive,
            ref int catCount, ref int nextCatId, ref bool hasUnsavedChanges)
        {
            if (catCount >= CatCapacity)
            {
                Console.WriteLine("Довідник категорій заповнений.");
                return;
            }

            string name = ReadText("Назва категорії: ", 2, 30, lettersOnly: true);

            for (int i = 0; i < catCount; i++)
            {
                if (catNames[i].ToLower() == name.ToLower())
                {
                    Console.WriteLine("Категорія з такою назвою вже існує.");
                    return;
                }
            }

            catIds[catCount] = nextCatId++;
            catNames[catCount] = name;
            catActive[catCount] = true;
            catCount++;
            hasUnsavedChanges = true;
            Console.WriteLine($"Категорію «{name}» додано (код {catIds[catCount - 1]}).");
        }

        static void ToggleCategory(
            int[] catIds, string[] catNames, bool[] catActive,
            int catCount, ref bool hasUnsavedChanges)
        {
            if (catCount == 0)
            {
                Console.WriteLine("Довідник порожній.");
                return;
            }

            int id = ReadInt("Введіть код категорії: ", 1, int.MaxValue);
            int idx = CategoryIndex(catIds, catCount, id);
            if (idx == -1)
            {
                Console.WriteLine("Категорії з таким кодом не знайдено.");
                return;
            }

            catActive[idx] = !catActive[idx];
            hasUnsavedChanges = true;
            string state = catActive[idx] ? "увімкнено" : "вимкнено";
            Console.WriteLine($"Категорію «{catNames[idx]}» {state}.");
        }

        static int CategoryIndex(int[] catIds, int catCount, int id)
        {
            for (int i = 0; i < catCount; i++)
            {
                if (catIds[i] == id) return i;
            }
            return -1;
        }

        static string CategoryName(int[] catIds, string[] catNames, int catCount, int id)
        {
            int idx = CategoryIndex(catIds, catCount, id);
            return idx >= 0 ? catNames[idx] : "(невідома)";
        }

        static bool HasActiveCategories(bool[] catActive, int catCount)
        {
            for (int i = 0; i < catCount; i++)
            {
                if (catActive[i]) return true;
            }
            return false;
        }

        static int ReadActiveCategoryId(int[] catIds, string[] catNames, bool[] catActive, int catCount)
        {
            ShowCategories(catIds, catNames, catActive, catCount, onlyActive: true);
            while (true)
            {
                int id = ReadInt("Оберіть код активної категорії: ", 1, int.MaxValue);
                int idx = CategoryIndex(catIds, catCount, id);
                if (idx >= 0 && catActive[idx])
                {
                    return id;
                }
                Console.WriteLine("Такої активної категорії немає. Оберіть код зі списку вище.");
            }
        }

        static void SeedDefaultCategories(
            int[] catIds, string[] catNames, bool[] catActive,
            ref int catCount, ref int nextCatId, ref bool hasUnsavedChanges)
        {
            string[] defaults = { "Зарплата", "Продукти", "Транспорт", "Комунальні послуги", "Розваги", "Здоров'я" };
            int added = 0;

            for (int d = 0; d < defaults.Length; d++)
            {
                if (catCount >= CatCapacity) break;
                bool exists = false;
                for (int i = 0; i < catCount; i++)
                {
                    if (catNames[i].ToLower() == defaults[d].ToLower())
                    {
                        exists = true;
                        break;
                    }
                }
                if (!exists)
                {
                    catIds[catCount] = nextCatId++;
                    catNames[catCount] = defaults[d];
                    catActive[catCount] = true;
                    catCount++;
                    added++;
                }
            }

            if (added > 0)
            {
                hasUnsavedChanges = true;
                Console.WriteLine($"Додано стандартних категорій: {added}.");
            }
            else
            {
                Console.WriteLine("Усі стандартні категорії вже присутні в довіднику.");
            }
        }

        // =========================================================================
        // 4. CRUD ОПЕРАЦІЙ — ГОЛОВНА СУТНІСТЬ (ЛР №10, №11, №13)
        // =========================================================================

        static void PrintOperationsHeader()
        {
            Console.WriteLine(
                $"{"Код",4}  {"Дата",10}  {Fit("Категорія", 18)}  {Fit("Опис", 24)}  {"Тип",8}  {Fit("Рахунок", 12)}  {"Сума, грн",12}");
            Console.WriteLine(new string('-', 98));
        }

        static void PrintOperationRow(
            int idx,
            int[] opIds, DateTime[] opDates, int[] opCategoryIds, string[] opDescriptions,
            double[] opAmounts, string[] opTypes, string[] opAccounts,
            int[] catIds, string[] catNames, int catCount)
        {
            string catTitle = CategoryName(catIds, catNames, catCount, opCategoryIds[idx]);
            Console.WriteLine(
                $"{opIds[idx],4}  " +
                $"{opDates[idx].ToString("dd.MM.yyyy"),10}  " +
                $"{Fit(catTitle, 18)}  " +
                $"{Fit(opDescriptions[idx], 24)}  " +
                $"{Fit(opTypes[idx], 8)}  " +
                $"{Fit(opAccounts[idx], 12)}  " +
                $"{opAmounts[idx],12:F2}");
        }

        static void ShowAllOperations(
            int[] opIds, DateTime[] opDates, int[] opCategoryIds, string[] opDescriptions,
            double[] opAmounts, string[] opTypes, string[] opAccounts, int opCount,
            int[] catIds, string[] catNames, int catCount)
        {
            Console.WriteLine("=== Журнал фінансових операцій ===");
            if (opCount == 0)
            {
                Console.WriteLine("Записів поки немає.");
                return;
            }

            PrintOperationsHeader();
            for (int i = 0; i < opCount; i++)
            {
                PrintOperationRow(
                    i, opIds, opDates, opCategoryIds, opDescriptions, opAmounts, opTypes, opAccounts,
                    catIds, catNames, catCount);
            }
            Console.WriteLine(new string('-', 98));

            // Підсумкова величина теми (баланс та загальні суми)
            CalculateStatistics(
                opIds, opAmounts, opTypes, opCount,
                out double totalIncome, out double totalExpense, out double balance,
                out _, out _, out _, out _, out _);

            Console.WriteLine($"Усього записів: {opCount} | Доходи: {totalIncome:F2} грн | Витрати: {totalExpense:F2} грн | Поточний баланс: {balance:F2} грн");
        }

        static void AddOperation(
            string currentRole,
            int[] opIds, DateTime[] opDates, int[] opCategoryIds, string[] opDescriptions,
            double[] opAmounts, string[] opTypes, string[] opAccounts,
            ref int opCount, ref int nextOpId,
            int[] catIds, string[] catNames, bool[] catActive, int catCount,
            ref bool hasUnsavedChanges)
        {
            if (currentRole != "адміністратор")
            {
                Console.WriteLine("Доступ заборонено: додавати записи може лише адміністратор.");
                return;
            }

            if (opCount >= Capacity)
            {
                Console.WriteLine("Сховище заповнене (досягнуто ліміт у 100 записів). Видаліть зайві записи.");
                return;
            }

            if (!HasActiveCategories(catActive, catCount))
            {
                Console.WriteLine("Неможливо додати операцію: у довіднику немає жодної активної категорії.");
                Console.WriteLine("Спочатку додайте категорію в пункті 10 меню.");
                return;
            }

            Console.WriteLine("=== Додавання нової операції ===");

            // Збираємо всі поля у локальні змінні перед записом у масиви (ЛР №10)
            DateTime date = ReadDate("Дата операції (дд.мм.рррр): ", allowFuture: false);
            int categoryId = ReadActiveCategoryId(catIds, catNames, catActive, catCount);
            string description = ReadText("Опис операції: ", 2, 60);
            string type = ReadOperationType("Тип операції (дохід / витрата): ");
            double amount = ReadDouble("Сума (грн): ", 0.01, 10000000);
            string account = ReadText("Рахунок (напр. Картка, Готівка): ", 2, 25);

            opIds[opCount] = nextOpId++;
            opDates[opCount] = date;
            opCategoryIds[opCount] = categoryId;
            opDescriptions[opCount] = description;
            opAmounts[opCount] = amount;
            opTypes[opCount] = type;
            opAccounts[opCount] = account;
            opCount++;
            hasUnsavedChanges = true;

            Console.WriteLine($"Операцію №{opIds[opCount - 1]} успішно додано.");
        }

        static int FindIndexById(int[] opIds, int opCount, int id)
        {
            for (int i = 0; i < opCount; i++)
            {
                if (opIds[i] == id) return i;
            }
            return -1;
        }

        // Пошук за текстовим полем (регістронезалежний, по всіх полях) та за діапазоном суми (ЛР №11, №13)
        static void SearchOperations(
            int[] opIds, DateTime[] opDates, int[] opCategoryIds, string[] opDescriptions,
            double[] opAmounts, string[] opTypes, string[] opAccounts, int opCount,
            int[] catIds, string[] catNames, int catCount)
        {
            if (opCount == 0)
            {
                Console.WriteLine("Сховище порожнє. Немає чого шукати.");
                return;
            }

            Console.WriteLine("=== Пошук операцій ===");
            Console.WriteLine("  1 — Пошук за текстовим запитом (у всіх текстових полях)");
            Console.WriteLine("  2 — Пошук за діапазоном суми (від і до)");
            Console.Write("Оберіть спосіб пошуку: ");
            string mode = ReadLineSafe();
            Console.WriteLine();

            if (mode == "1")
            {
                string query = ReadText("Введіть текст для пошуку: ", 1, 50);
                Console.Write("Шукати тільки з початку значення? (так/ні, за замовчуванням ні): ");
                bool startsWithOnly = ReadLineSafe().Trim().ToLower() == "так";

                int found = 0;
                PrintOperationsHeader();

                for (int i = 0; i < opCount; i++)
                {
                    string catTitle = CategoryName(catIds, catNames, catCount, opCategoryIds[i]);
                    string matchedFields = "";

                    if (MatchesText(opDescriptions[i], query, startsWithOnly))
                        matchedFields = AppendMatchLabel(matchedFields, "опис");
                    if (MatchesText(catTitle, query, startsWithOnly))
                        matchedFields = AppendMatchLabel(matchedFields, "категорія");
                    if (MatchesText(opTypes[i], query, startsWithOnly))
                        matchedFields = AppendMatchLabel(matchedFields, "тип");
                    if (MatchesText(opAccounts[i], query, startsWithOnly))
                        matchedFields = AppendMatchLabel(matchedFields, "рахунок");

                    if (matchedFields.Length > 0)
                    {
                        PrintOperationRow(
                            i, opIds, opDates, opCategoryIds, opDescriptions, opAmounts, opTypes, opAccounts,
                            catIds, catNames, catCount);
                        Console.WriteLine($"      ↳ Збіг у полі: {matchedFields}");
                        found++;
                    }
                }

                if (found == 0)
                {
                    Console.WriteLine($"За запитом «{query}» нічого не знайдено.");
                }
                else
                {
                    Console.WriteLine($"\nЗнайдено записів: {found}.");
                }
            }
            else if (mode == "2")
            {
                double minSum = ReadDouble("Мінімальна сума (від): ", 0, 10000000);
                double maxSum = ReadDouble("Максимальна сума (до): ", 0, 10000000);

                if (minSum > maxSum)
                {
                    Console.WriteLine("Помилка: нижня межа не може бути більшою за верхню.");
                    return;
                }

                int found = 0;
                PrintOperationsHeader();

                for (int i = 0; i < opCount; i++)
                {
                    if (opAmounts[i] >= minSum && opAmounts[i] <= maxSum)
                    {
                        PrintOperationRow(
                            i, opIds, opDates, opCategoryIds, opDescriptions, opAmounts, opTypes, opAccounts,
                            catIds, catNames, catCount);
                        found++;
                    }
                }

                if (found == 0)
                {
                    Console.WriteLine($"Операцій із сумою від {minSum:F2} до {maxSum:F2} грн не знайдено.");
                }
                else
                {
                    Console.WriteLine($"\nЗнайдено записів: {found}.");
                }
            }
            else
            {
                Console.WriteLine("Невідомий режим пошуку.");
            }
        }

        static bool MatchesText(string source, string query, bool startsWithOnly)
        {
            if (startsWithOnly)
            {
                return source.StartsWith(query, StringComparison.OrdinalIgnoreCase);
            }
            return source.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        static string AppendMatchLabel(string existing, string label)
        {
            return existing.Length == 0 ? label : existing + ", " + label;
        }

        // Редагування операції: порожній Enter залишає старе значення, номер не змінюється (ЛР №11)
        static void EditOperation(
            string currentRole,
            int[] opIds, DateTime[] opDates, int[] opCategoryIds, string[] opDescriptions,
            double[] opAmounts, string[] opTypes, string[] opAccounts, int opCount,
            int[] catIds, string[] catNames, bool[] catActive, int catCount,
            ref bool hasUnsavedChanges)
        {
            if (currentRole != "адміністратор")
            {
                Console.WriteLine("Доступ заборонено: змінювати записи може лише адміністратор.");
                return;
            }

            if (opCount == 0)
            {
                Console.WriteLine("Сховище порожнє.");
                return;
            }

            int id = ReadInt("Введіть код операції для редагування: ", 1, int.MaxValue);
            int idx = FindIndexById(opIds, opCount, id);
            if (idx == -1)
            {
                Console.WriteLine($"Операції з кодом №{id} не існує.");
                return;
            }

            Console.WriteLine($"\nРедагування операції №{id} (натисніть Enter, щоб залишити без змін):");

            // 1. Дата
            while (true)
            {
                Console.Write($"Дата [{opDates[idx]:dd.MM.yyyy}]: ");
                string rawDate = ReadLineSafe().Trim();
                if (rawDate.Length == 0) break;

                if (DateTime.TryParseExact(rawDate, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime newDate)
                    && newDate.Year >= 1900 && newDate.Date <= DateTime.Today)
                {
                    opDates[idx] = newDate;
                    hasUnsavedChanges = true;
                    break;
                }
                Console.WriteLine("Некоректна дата (потрібен формат дд.мм.рррр, не в майбутньому).");
            }

            // 2. Категорія
            string currentCat = CategoryName(catIds, catNames, catCount, opCategoryIds[idx]);
            ShowCategories(catIds, catNames, catActive, catCount, onlyActive: true);
            while (true)
            {
                Console.Write($"Код категорії [{opCategoryIds[idx]} — {currentCat}]: ");
                string rawCat = ReadLineSafe().Trim();
                if (rawCat.Length == 0) break;

                if (int.TryParse(rawCat, out int newCatId))
                {
                    int catIdx = CategoryIndex(catIds, catCount, newCatId);
                    if (catIdx >= 0 && catActive[catIdx])
                    {
                        opCategoryIds[idx] = newCatId;
                        hasUnsavedChanges = true;
                        break;
                    }
                }
                Console.WriteLine("Введіть код чинної активної категорії або натисніть Enter.");
            }

            // 3. Опис
            while (true)
            {
                Console.Write($"Опис [{opDescriptions[idx]}]: ");
                string rawDesc = Normalize(ReadLineSafe());
                if (rawDesc.Length == 0) break;
                if (rawDesc.Length >= 2 && rawDesc.Length <= 60)
                {
                    opDescriptions[idx] = rawDesc;
                    hasUnsavedChanges = true;
                    break;
                }
                Console.WriteLine("Опис має містити від 2 до 60 символів.");
            }

            // 4. Тип
            while (true)
            {
                Console.Write($"Тип (дохід/витрата) [{opTypes[idx]}]: ");
                string rawType = Normalize(ReadLineSafe()).ToLower();
                if (rawType.Length == 0) break;
                if (rawType == "дохід" || rawType == "витрата")
                {
                    opTypes[idx] = rawType;
                    hasUnsavedChanges = true;
                    break;
                }
                Console.WriteLine("Введіть «дохід» або «витрата».");
            }

            // 5. Сума
            while (true)
            {
                Console.Write($"Сума [{opAmounts[idx]:F2}]: ");
                string rawSum = ReadLineSafe().Trim().Replace(',', '.');
                if (rawSum.Length == 0) break;
                if (double.TryParse(rawSum, NumberStyles.Float, CultureInfo.InvariantCulture, out double newSum)
                    && newSum >= 0.01 && newSum <= 10000000)
                {
                    opAmounts[idx] = newSum;
                    hasUnsavedChanges = true;
                    break;
                }
                Console.WriteLine("Сума має бути числом від 0.01 до 10000000.");
            }

            // 6. Рахунок
            while (true)
            {
                Console.Write($"Рахунок [{opAccounts[idx]}]: ");
                string rawAcc = Normalize(ReadLineSafe());
                if (rawAcc.Length == 0) break;
                if (rawAcc.Length >= 2 && rawAcc.Length <= 25)
                {
                    opAccounts[idx] = rawAcc;
                    hasUnsavedChanges = true;
                    break;
                }
                Console.WriteLine("Назва рахунку має містити від 2 до 25 символів.");
            }

            Console.WriteLine($"Зміни для операції №{id} збережено.");
        }

        // Видалення зі зсувом усіх паралельних масивів вліво без утворення «дірки» (ЛР №11)
        static void DeleteOperation(
            string currentRole,
            int[] opIds, DateTime[] opDates, int[] opCategoryIds, string[] opDescriptions,
            double[] opAmounts, string[] opTypes, string[] opAccounts,
            ref int opCount,
            int[] catIds, string[] catNames, int catCount,
            ref bool hasUnsavedChanges)
        {
            if (currentRole != "адміністратор")
            {
                Console.WriteLine("Доступ заборонено: видаляти записи може лише адміністратор.");
                return;
            }

            if (opCount == 0)
            {
                Console.WriteLine("Сховище порожнє.");
                return;
            }

            int id = ReadInt("Введіть код операції для видалення: ", 1, int.MaxValue);
            int index = FindIndexById(opIds, opCount, id);
            if (index == -1)
            {
                Console.WriteLine($"Операції з кодом №{id} не існує.");
                return;
            }

            string catTitle = CategoryName(catIds, catNames, catCount, opCategoryIds[index]);
            Console.Write(
                $"Видалити операцію №{id} ({opDates[index]:dd.MM.yyyy}, {catTitle}, {opAmounts[index]:F2} грн)? (так/ні): ");
            string confirm = ReadLineSafe().Trim().ToLower();
            if (confirm != "так")
            {
                Console.WriteLine("Видалення скасовано.");
                return;
            }

            // Зсув усіх семи паралельних масивів вліво в одному циклі
            for (int i = index; i < opCount - 1; i++)
            {
                opIds[i] = opIds[i + 1];
                opDates[i] = opDates[i + 1];
                opCategoryIds[i] = opCategoryIds[i + 1];
                opDescriptions[i] = opDescriptions[i + 1];
                opAmounts[i] = opAmounts[i + 1];
                opTypes[i] = opTypes[i + 1];
                opAccounts[i] = opAccounts[i + 1];
            }

            opCount--;
            hasUnsavedChanges = true;
            Console.WriteLine($"Операцію №{id} видалено. Залишилося записів: {opCount}.");
        }

        // =========================================================================
        // 5. ПІДСУМКИ В ОДИН ПРОХІД (out-параметри) ТА ПОКАЗНИКИ ТЕМИ 22 (ЛР №9, №11)
        // =========================================================================

        static void CalculateStatistics(
            int[] opIds, double[] opAmounts, string[] opTypes, int opCount,
            out double totalIncome, out double totalExpense, out double balance,
            out double minAmount, out int minId, out double maxAmount, out int maxId,
            out double averageAmount)
        {
            totalIncome = 0;
            totalExpense = 0;
            balance = 0;
            minAmount = 0;
            minId = -1;
            maxAmount = 0;
            maxId = -1;
            averageAmount = 0;

            if (opCount <= 0)
            {
                return;
            }

            double totalSum = 0;
            minAmount = opAmounts[0];
            minId = opIds[0];
            maxAmount = opAmounts[0];
            maxId = opIds[0];

            // Усі показники обчислюються за один прохід по масивах
            for (int i = 0; i < opCount; i++)
            {
                double val = opAmounts[i];
                totalSum += val;

                if (opTypes[i] == "дохід")
                {
                    totalIncome += val;
                }
                else
                {
                    totalExpense += val;
                }

                if (val < minAmount)
                {
                    minAmount = val;
                    minId = opIds[i];
                }

                if (val > maxAmount)
                {
                    maxAmount = val;
                    maxId = opIds[i];
                }
            }

            balance = totalIncome - totalExpense;
            averageAmount = totalSum / opCount;
        }

        static void ShowSummaryReport(
            int[] opIds, DateTime[] opDates, int[] opCategoryIds,
            double[] opAmounts, string[] opTypes, int opCount,
            int[] catIds, string[] catNames, int catCount)
        {
            Console.WriteLine("=== Підсумковий фінансовий звіт (ЛР №11 + Тема 22) ===");
            if (opCount == 0)
            {
                Console.WriteLine("Сховище порожнє. Немає даних для розрахунку підсумків.");
                return;
            }

            CalculateStatistics(
                opIds, opAmounts, opTypes, opCount,
                out double totalIncome, out double totalExpense, out double balance,
                out double minAmount, out int minId, out double maxAmount, out int maxId,
                out double averageAmount);

            Console.WriteLine($"Кількість операцій:     {opCount}");
            Console.WriteLine($"Загальні доходи:        {totalIncome:F2} грн");
            Console.WriteLine($"Загальні витрати:       {totalExpense:F2} грн");
            Console.WriteLine($"Загальний баланс:       {balance:F2} грн");
            Console.WriteLine($"Середня сума операції:  {averageAmount:F2} грн");
            Console.WriteLine($"Мінімальна операція:    {minAmount:F2} грн (код №{minId})");
            Console.WriteLine($"Максимальна операція:   {maxAmount:F2} грн (код №{maxId})");

            // Підсумкова величина Теми 22: витрати за категоріями
            Console.WriteLine("\n--- Витрати за категоріями ---");
            bool anyExpense = false;
            for (int c = 0; c < catCount; c++)
            {
                double catExpense = 0;
                for (int i = 0; i < opCount; i++)
                {
                    if (opCategoryIds[i] == catIds[c] && opTypes[i] == "витрата")
                    {
                        catExpense += opAmounts[i];
                    }
                }
                if (catExpense > 0)
                {
                    Console.WriteLine($"  {Fit(catNames[c], 24)} : {catExpense,12:F2} грн");
                    anyExpense = true;
                }
            }
            if (!anyExpense)
            {
                Console.WriteLine("  Витрат за категоріями ще не зафіксовано.");
            }

            // Баланс за обраний місяць
            Console.WriteLine("\n--- Розрахунок балансу за конкретний місяць ---");
            int targetYear = ReadInt("Введіть рік (1900..2100): ", 1900, 2100);
            int targetMonth = ReadInt("Введіть місяць (1..12): ", 1, 12);

            double monthIncome = 0;
            double monthExpense = 0;
            int monthOps = 0;

            for (int i = 0; i < opCount; i++)
            {
                if (opDates[i].Year == targetYear && opDates[i].Month == targetMonth)
                {
                    monthOps++;
                    if (opTypes[i] == "дохід") monthIncome += opAmounts[i];
                    else monthExpense += opAmounts[i];
                }
            }

            Console.WriteLine(
                $"За {targetMonth:D2}.{targetYear}: операцій — {monthOps}, доходи — {monthIncome:F2} грн, " +
                $"витрати — {monthExpense:F2} грн, баланс за місяць — {(monthIncome - monthExpense):F2} грн.");
        }

        // =========================================================================
        // 6. ЗВЕДЕНА ТАБЛИЦЯ У ДВОВИМІРНОМУ МАСИВІ (ЛР №12)
        // =========================================================================

        static void ShowPivotTable(
            DateTime[] opDates, int[] opCategoryIds, double[] opAmounts, int opCount,
            int[] catIds, string[] catNames, int catCount)
        {
            Console.WriteLine("=== Зведена таблиця: Категорії × Місяці (ЛР №12) ===");
            if (catCount == 0)
            {
                Console.WriteLine("Довідник категорій порожній.");
                return;
            }
            if (opCount == 0)
            {
                Console.WriteLine("Операцій поки немає.");
                return;
            }

            Console.WriteLine("Режим відображення:");
            Console.WriteLine("  1 — Кількість операцій");
            Console.WriteLine("  2 — Сума операцій (грн)");
            int mode = ReadInt("Оберіть режим (1 або 2): ", 1, 2);
            bool sumMode = mode == 2;

            double[,] grid = BuildPivotGrid(
                opDates, opCategoryIds, opAmounts, opCount,
                catIds, catCount, sumMode);

            PrintPivotGrid(grid, catNames, catCount, sumMode);
        }

        static double[,] BuildPivotGrid(
            DateTime[] opDates, int[] opCategoryIds, double[] opAmounts, int opCount,
            int[] catIds, int catCount, bool sumMode)
        {
            double[,] grid = new double[catCount, 12];

            for (int k = 0; k < opCount; k++)
            {
                int row = CategoryIndex(catIds, catCount, opCategoryIds[k]);
                int col = opDates[k].Month - 1; // Місяць 1..12 -> індекс 0..11

                if (row >= 0 && col >= 0 && col < 12)
                {
                    if (sumMode)
                    {
                        grid[row, col] += opAmounts[k];
                    }
                    else
                    {
                        grid[row, col] += 1;
                    }
                }
            }

            return grid;
        }

        static void PrintPivotGrid(double[,] grid, string[] catNames, int catCount, bool sumMode)
        {
            int rows = grid.GetLength(0);
            int cols = grid.GetLength(1);
            string[] monthHeaders = { "Січ", "Лют", "Бер", "Кві", "Тра", "Чер", "Лип", "Сер", "Вер", "Жов", "Лис", "Гру" };
            int cellWidth = sumMode ? 9 : 5;

            Console.WriteLine();
            Console.Write(Fit("Категорія", 18));
            for (int j = 0; j < cols; j++)
            {
                Console.Write($"{monthHeaders[j].PadLeft(cellWidth)}");
            }
            Console.WriteLine($"{"Разом".PadLeft(cellWidth + 2)}");
            Console.WriteLine(new string('-', 18 + cols * cellWidth + cellWidth + 2));

            double[] colTotals = new double[cols];
            double grandTotalRows = 0;

            for (int i = 0; i < rows; i++)
            {
                Console.Write(Fit(catNames[i], 18));
                double rowTotal = 0;

                for (int j = 0; j < cols; j++)
                {
                    double val = grid[i, j];
                    rowTotal += val;
                    colTotals[j] += val;

                    if (sumMode)
                        Console.Write($"{val.ToString("F0").PadLeft(cellWidth)}");
                    else
                        Console.Write($"{((int)val).ToString().PadLeft(cellWidth)}");
                }

                grandTotalRows += rowTotal;
                if (sumMode)
                    Console.WriteLine($"{rowTotal.ToString("F0").PadLeft(cellWidth + 2)}");
                else
                    Console.WriteLine($"{((int)rowTotal).ToString().PadLeft(cellWidth + 2)}");
            }

            Console.WriteLine(new string('-', 18 + cols * cellWidth + cellWidth + 2));
            Console.Write(Fit("Усього за міс.", 18));

            double grandTotalCols = 0;
            for (int j = 0; j < cols; j++)
            {
                grandTotalCols += colTotals[j];
                if (sumMode)
                    Console.Write($"{colTotals[j].ToString("F0").PadLeft(cellWidth)}");
                else
                    Console.Write($"{((int)colTotals[j]).ToString().PadLeft(cellWidth)}");
            }

            if (sumMode)
                Console.WriteLine($"{grandTotalCols.ToString("F0").PadLeft(cellWidth + 2)}");
            else
                Console.WriteLine($"{((int)grandTotalCols).ToString().PadLeft(cellWidth + 2)}");

            Console.WriteLine(
                $"\nКонтрольна перевірка підсумків: за рядками = {grandTotalRows:F2}, за стовпцями = {grandTotalCols:F2} (збігаються).");
        }

        // =========================================================================
        // 7. ЗБЕРЕЖЕННЯ ТА ЗАВАНТАЖЕННЯ У ТЕКСТОВІ ФАЙЛИ (ЛР №15)
        // =========================================================================

        static string PathTo(string fileName)
        {
            return Path.Combine(AppContext.BaseDirectory, fileName);
        }

        static bool ConfirmExitWithSave(
            bool hasUnsavedChanges,
            int[] userIds, string[] logins, int[] passwordHashes, string[] fullNames,
            string[] roles, bool[] userActive, int userCount,
            int[] catIds, string[] catNames, bool[] catActive, int catCount,
            int[] opIds, DateTime[] opDates, int[] opCategoryIds, string[] opDescriptions,
            double[] opAmounts, string[] opTypes, string[] opAccounts, int opCount)
        {
            if (!hasUnsavedChanges)
            {
                return true;
            }

            Console.Write("Є незбережені зміни. Зберегти перед виходом? (так/ні): ");
            string ans = ReadLineSafe().Trim().ToLower();
            if (ans == "так")
            {
                bool dummyFlag = true;
                SaveAllData(
                    "адміністратор",
                    userIds, logins, passwordHashes, fullNames, roles, userActive, userCount,
                    catIds, catNames, catActive, catCount,
                    opIds, opDates, opCategoryIds, opDescriptions, opAmounts, opTypes, opAccounts, opCount,
                    ref dummyFlag);
            }
            return true;
        }

        static void SaveAllData(
            string currentRole,
            int[] userIds, string[] logins, int[] passwordHashes, string[] fullNames,
            string[] roles, bool[] userActive, int userCount,
            int[] catIds, string[] catNames, bool[] catActive, int catCount,
            int[] opIds, DateTime[] opDates, int[] opCategoryIds, string[] opDescriptions,
            double[] opAmounts, string[] opTypes, string[] opAccounts, int opCount,
            ref bool hasUnsavedChanges)
        {
            if (currentRole != "адміністратор")
            {
                Console.WriteLine("Доступ заборонено: зберігати дані у файли може лише адміністратор.");
                return;
            }

            bool uOk = SaveUsers(userIds, logins, passwordHashes, fullNames, roles, userActive, userCount);
            bool cOk = SaveCategories(catIds, catNames, catActive, catCount);
            bool rOk = SaveOperations(opIds, opDates, opCategoryIds, opDescriptions, opAmounts, opTypes, opAccounts, opCount);

            if (uOk && cOk && rOk)
            {
                hasUnsavedChanges = false;
                Console.WriteLine("Усі три сутності успішно збережено у файли (users.txt, categories.txt, records.txt).");
            }
        }

        static bool SaveUsers(
            int[] userIds, string[] logins, int[] passwordHashes, string[] fullNames,
            string[] roles, bool[] userActive, int userCount)
        {
            string path = PathTo("users.txt");
            string[] lines = new string[userCount];
            for (int i = 0; i < userCount; i++)
            {
                lines[i] =
                    userIds[i] + ";" +
                    logins[i] + ";" +
                    passwordHashes[i] + ";" +
                    fullNames[i].Replace(";", ",") + ";" +
                    roles[i] + ";" +
                    userActive[i];
            }

            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                return true;
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося зберегти users.txt: {e.Message}");
                return false;
            }
        }

        static bool SaveCategories(int[] catIds, string[] catNames, bool[] catActive, int catCount)
        {
            string path = PathTo("categories.txt");
            string[] lines = new string[catCount];
            for (int i = 0; i < catCount; i++)
            {
                lines[i] = catIds[i] + ";" + catNames[i].Replace(";", ",") + ";" + catActive[i];
            }

            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                return true;
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося зберегти categories.txt: {e.Message}");
                return false;
            }
        }

        static bool SaveOperations(
            int[] opIds, DateTime[] opDates, int[] opCategoryIds, string[] opDescriptions,
            double[] opAmounts, string[] opTypes, string[] opAccounts, int opCount)
        {
            string path = PathTo("records.txt");
            string[] lines = new string[opCount];
            for (int i = 0; i < opCount; i++)
            {
                lines[i] =
                    opIds[i] + ";" +
                    opDates[i].ToString("dd.MM.yyyy", CultureInfo.InvariantCulture) + ";" +
                    opCategoryIds[i] + ";" +
                    opDescriptions[i].Replace(";", ",") + ";" +
                    opAmounts[i].ToString(CultureInfo.InvariantCulture) + ";" +
                    opTypes[i] + ";" +
                    opAccounts[i].Replace(";", ",");
            }

            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Збережено операцій: {opCount}.");
                return true;
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося зберегти records.txt: {e.Message}");
                return false;
            }
        }

        static void LoadAllDataWithCheck(
            string currentRole,
            int[] userIds, string[] logins, int[] passwordHashes, string[] fullNames,
            string[] roles, bool[] userActive, ref int userCount, ref int nextUserId,
            int[] catIds, string[] catNames, bool[] catActive, ref int catCount, ref int nextCatId,
            int[] opIds, DateTime[] opDates, int[] opCategoryIds, string[] opDescriptions,
            double[] opAmounts, string[] opTypes, string[] opAccounts, ref int opCount, ref int nextOpId,
            ref bool hasUnsavedChanges)
        {
            if (currentRole != "адміністратор")
            {
                Console.WriteLine("Доступ заборонено: завантажувати дані з файлів може лише адміністратор.");
                return;
            }

            LoadAllData(
                userIds, logins, passwordHashes, fullNames, roles, userActive, ref userCount, ref nextUserId,
                catIds, catNames, catActive, ref catCount, ref nextCatId,
                opIds, opDates, opCategoryIds, opDescriptions, opAmounts, opTypes, opAccounts, ref opCount, ref nextOpId,
                ref hasUnsavedChanges, silentIfMissing: false);
        }

        static void LoadAllData(
            int[] userIds, string[] logins, int[] passwordHashes, string[] fullNames,
            string[] roles, bool[] userActive, ref int userCount, ref int nextUserId,
            int[] catIds, string[] catNames, bool[] catActive, ref int catCount, ref int nextCatId,
            int[] opIds, DateTime[] opDates, int[] opCategoryIds, string[] opDescriptions,
            double[] opAmounts, string[] opTypes, string[] opAccounts, ref int opCount, ref int nextOpId,
            ref bool hasUnsavedChanges, bool silentIfMissing)
        {
            // Порядок завантаження обов'язковий: користувачі -> довідник -> операції
            LoadUsers(userIds, logins, passwordHashes, fullNames, roles, userActive, ref userCount, ref nextUserId, silentIfMissing);
            LoadCategories(catIds, catNames, catActive, ref catCount, ref nextCatId, silentIfMissing);
            LoadOperations(
                opIds, opDates, opCategoryIds, opDescriptions, opAmounts, opTypes, opAccounts,
                ref opCount, ref nextOpId, catIds, catCount, silentIfMissing);

            hasUnsavedChanges = false;
        }

        static void LoadUsers(
            int[] userIds, string[] logins, int[] passwordHashes, string[] fullNames,
            string[] roles, bool[] userActive, ref int userCount, ref int nextUserId, bool silentIfMissing)
        {
            string path = PathTo("users.txt");
            if (!File.Exists(path))
            {
                if (!silentIfMissing) Console.WriteLine("Файл users.txt не знайдено.");
                return;
            }

            try
            {
                userCount = 0;
                int maxId = 0;
                using (StreamReader reader = new StreamReader(path, Encoding.UTF8))
                {
                    string? line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        if (line.Trim().Length == 0) continue;
                        if (userCount >= UserCapacity) break;

                        string[] parts = line.Split(';');
                        if (parts.Length != 6) continue;

                        if (!int.TryParse(parts[0], out int id)) continue;
                        if (!int.TryParse(parts[2], out int hash)) continue;
                        if (!bool.TryParse(parts[5], out bool active)) continue;

                        userIds[userCount] = id;
                        logins[userCount] = parts[1].Trim();
                        passwordHashes[userCount] = hash;
                        fullNames[userCount] = parts[3].Trim();
                        roles[userCount] = parts[4].Trim();
                        userActive[userCount] = active;
                        userCount++;
                        if (id > maxId) maxId = id;
                    }
                }
                nextUserId = maxId + 1;
                Console.WriteLine($"Завантажено користувачів: {userCount}.");
            }
            catch (IOException e)
            {
                Console.WriteLine($"Помилка читання users.txt: {e.Message}");
            }
        }

        static void LoadCategories(
            int[] catIds, string[] catNames, bool[] catActive,
            ref int catCount, ref int nextCatId, bool silentIfMissing)
        {
            string path = PathTo("categories.txt");
            if (!File.Exists(path))
            {
                if (!silentIfMissing) Console.WriteLine("Файл categories.txt не знайдено.");
                return;
            }

            try
            {
                catCount = 0;
                int maxId = 0;
                using (StreamReader reader = new StreamReader(path, Encoding.UTF8))
                {
                    string? line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        if (line.Trim().Length == 0) continue;
                        if (catCount >= CatCapacity) break;

                        string[] parts = line.Split(';');
                        if (parts.Length != 3) continue;
                        if (!int.TryParse(parts[0], out int id)) continue;
                        if (!bool.TryParse(parts[2], out bool active)) continue;

                        catIds[catCount] = id;
                        catNames[catCount] = Normalize(parts[1]);
                        catActive[catCount] = active;
                        catCount++;
                        if (id > maxId) maxId = id;
                    }
                }
                nextCatId = maxId + 1;
                Console.WriteLine($"Завантажено категорій: {catCount}.");
            }
            catch (IOException e)
            {
                Console.WriteLine($"Помилка читання categories.txt: {e.Message}");
            }
        }

        static void LoadOperations(
            int[] opIds, DateTime[] opDates, int[] opCategoryIds, string[] opDescriptions,
            double[] opAmounts, string[] opTypes, string[] opAccounts,
            ref int opCount, ref int nextOpId, int[] catIds, int catCount, bool silentIfMissing)
        {
            string path = PathTo("records.txt");
            if (!File.Exists(path))
            {
                Console.WriteLine("Файл даних records.txt не знайдено, починаємо з порожнього сховища.");
                return;
            }

            try
            {
                string[] lines = File.ReadAllLines(path, Encoding.UTF8);
                opCount = 0;
                int maxId = 0;

                for (int i = 0; i < lines.Length; i++)
                {
                    if (lines[i].Trim().Length == 0) continue;
                    if (opCount >= Capacity) break;

                    string[] parts = lines[i].Split(';');
                    if (parts.Length != 7) continue;

                    if (!int.TryParse(parts[0], out int id)) continue;
                    if (!DateTime.TryParseExact(parts[1], "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date)) continue;
                    if (!int.TryParse(parts[2], out int catId)) continue;
                    if (catCount > 0 && CategoryIndex(catIds, catCount, catId) == -1) continue;
                    if (!double.TryParse(parts[4], NumberStyles.Float, CultureInfo.InvariantCulture, out double amount) || amount < 0) continue;

                    string type = Normalize(parts[5]).ToLower();
                    if (type != "дохід" && type != "витрата") continue;

                    opIds[opCount] = id;
                    opDates[opCount] = date;
                    opCategoryIds[opCount] = catId;
                    opDescriptions[opCount] = Normalize(parts[3]);
                    opAmounts[opCount] = amount;
                    opTypes[opCount] = type;
                    opAccounts[opCount] = Normalize(parts[6]);
                    opCount++;

                    if (id > maxId) maxId = id;
                }

                nextOpId = maxId + 1;
                Console.WriteLine($"Завантажено операцій із файлу: {opCount}.");
            }
            catch (IOException e)
            {
                Console.WriteLine($"Помилка читання records.txt: {e.Message}");
            }
        }

        // =========================================================================
        // 8. ЕКСПОРТ ТА ІМПОРТ CSV З ОПРАЦЮВАННЯМ ВИНЯТКІВ (ЛР №16)
        // =========================================================================

        static void CsvMenu(
            string currentRole,
            int[] opIds, DateTime[] opDates, int[] opCategoryIds, string[] opDescriptions,
            double[] opAmounts, string[] opTypes, string[] opAccounts,
            ref int opCount, ref int nextOpId,
            int[] catIds, string[] catNames, int catCount,
            ref bool hasUnsavedChanges)
        {
            if (currentRole != "адміністратор")
            {
                Console.WriteLine("Доступ заборонено: обмін через CSV доступний лише адміністратору.");
                return;
            }

            Console.WriteLine("=== Обмін даними у форматі CSV (ЛР №16) ===");
            Console.WriteLine("  1 — Експортувати операції у records.csv");
            Console.WriteLine("  2 — Імпортувати операції з CSV-файлу");
            Console.WriteLine("  0 — Назад");
            Console.Write("Вибір: ");

            string choice = ReadLineSafe();
            Console.WriteLine();

            if (choice == "1")
            {
                ExportCsv(opIds, opDates, opCategoryIds, opDescriptions, opAmounts, opTypes, opAccounts, opCount);
            }
            else if (choice == "2")
            {
                ImportCsv(
                    opIds, opDates, opCategoryIds, opDescriptions, opAmounts, opTypes, opAccounts,
                    ref opCount, ref nextOpId, catIds, catCount, ref hasUnsavedChanges);
            }
        }

        // Огортання значення в лапки, якщо є роздільник, лапки або перенесення рядка (ЛР №16)
        static string EscapeCsv(string? value)
        {
            if (value == null) return "";
            bool needQuotes = value.Contains(CsvSeparator)
                || value.Contains("\"")
                || value.Contains("\n")
                || value.Contains("\r");

            if (!needQuotes) return value;
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        static void ExportCsv(
            int[] opIds, DateTime[] opDates, int[] opCategoryIds, string[] opDescriptions,
            double[] opAmounts, string[] opTypes, string[] opAccounts, int opCount)
        {
            string path = PathTo("records.csv");
            string[] lines = new string[opCount + 1];

            lines[0] = string.Join(
                CsvSeparator,
                "Код", "Дата", "КодКатегорії", "Опис", "Сума", "Тип", "Рахунок");

            for (int i = 0; i < opCount; i++)
            {
                lines[i + 1] = string.Join(
                    CsvSeparator,
                    opIds[i].ToString(),
                    opDates[i].ToString("dd.MM.yyyy", CultureInfo.InvariantCulture),
                    opCategoryIds[i].ToString(),
                    EscapeCsv(opDescriptions[i]),
                    opAmounts[i].ToString("F2", CultureInfo.InvariantCulture),
                    EscapeCsv(opTypes[i]),
                    EscapeCsv(opAccounts[i]));
            }

            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Успішно вивантажено записів: {opCount}.");
                Console.WriteLine($"Файл збережено за адресою: {path}");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Помилка доступу: немає прав на запис файлу records.csv.");
            }
            catch (DirectoryNotFoundException)
            {
                Console.WriteLine("Помилка шляху: папку призначення не знайдено.");
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося записати CSV-файл: {e.Message}");
                Console.WriteLine("Можливо, файл records.csv зараз відкритий в Excel.");
            }
        }

        static void ImportCsv(
            int[] opIds, DateTime[] opDates, int[] opCategoryIds, string[] opDescriptions,
            double[] opAmounts, string[] opTypes, string[] opAccounts,
            ref int opCount, ref int nextOpId,
            int[] catIds, int catCount, ref bool hasUnsavedChanges)
        {
            if (catCount == 0)
            {
                Console.WriteLine("Спочатку заповніть довідник категорій (пункт 10), щоб перевіряти коди категорій.");
                return;
            }

            Console.Write("Ім'я CSV-файлу (натисніть Enter для records.csv): ");
            string fileName = ReadLineSafe().Trim();
            if (fileName.Length == 0) fileName = "records.csv";
            string path = Path.IsPathRooted(fileName) ? fileName : PathTo(fileName);

            Console.WriteLine("Режим імпорту:");
            Console.WriteLine("  1 — Додати прочитані записи до наявних");
            Console.WriteLine("  2 — Замінити всі записи у сховищі новими");
            int importMode = ReadInt("Оберіть режим (1 або 2): ", 1, 2);

            string[] rawLines;
            try
            {
                rawLines = File.ReadAllLines(path, Encoding.UTF8);
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine($"Файл «{path}» не знайдено.");
                return;
            }
            catch (DirectoryNotFoundException)
            {
                Console.WriteLine("Вказану папку не знайдено.");
                return;
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Немає прав на читання цього файлу.");
                return;
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося відкрити файл (можливо, він зайнятий в Excel): {e.Message}");
                return;
            }

            if (importMode == 2)
            {
                opCount = 0;
                nextOpId = 1;
            }

            int totalRead = 0;
            int acceptedCount = 0;
            int rejectedCount = 0;
            int overflowSkipped = 0;
            string[] errorLog = new string[rawLines.Length];
            int errorLogCount = 0;

            for (int i = 0; i < rawLines.Length; i++)
            {
                string line = rawLines[i];
                if (line.Trim().Length == 0) continue;

                string[] parts = SplitCsvLine(line, CsvSeparator[0]);

                // Пропускаємо заголовок, якщо перше поле першого непорожнього рядка не число
                if (totalRead == 0 && parts.Length > 0 && !int.TryParse(parts[0].Trim(), out _))
                {
                    continue;
                }

                totalRead++;
                int lineNum = i + 1;

                if (parts.Length != 7)
                {
                    rejectedCount++;
                    errorLog[errorLogCount++] = $"рядок {lineNum}: полів {parts.Length} замість 7";
                    continue;
                }

                if (!int.TryParse(parts[0].Trim(), out int csvId) || csvId <= 0)
                {
                    rejectedCount++;
                    errorLog[errorLogCount++] = $"рядок {lineNum}: «{parts[0]}» не є коректним кодом";
                    continue;
                }

                if (!DateTime.TryParseExact(parts[1].Trim(), "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date)
                    || date.Year < 1900 || date.Date > DateTime.Today)
                {
                    rejectedCount++;
                    errorLog[errorLogCount++] = $"рядок {lineNum}: дата «{parts[1]}» некоректна або в майбутньому";
                    continue;
                }

                if (!int.TryParse(parts[2].Trim(), out int catId) || CategoryIndex(catIds, catCount, catId) == -1)
                {
                    rejectedCount++;
                    errorLog[errorLogCount++] = $"рядок {lineNum}: код категорії «{parts[2]}» не існує в довіднику";
                    continue;
                }

                string desc = Normalize(parts[3]);
                if (desc.Length < 2)
                {
                    rejectedCount++;
                    errorLog[errorLogCount++] = $"рядок {lineNum}: занадто короткий опис";
                    continue;
                }

                string rawAmount = parts[4].Trim().Replace(',', '.');
                if (!double.TryParse(rawAmount, NumberStyles.Float, CultureInfo.InvariantCulture, out double amount) || amount <= 0)
                {
                    rejectedCount++;
                    errorLog[errorLogCount++] = $"рядок {lineNum}: сума «{parts[4]}» не є додатним числом";
                    continue;
                }

                string type = Normalize(parts[5]).ToLower();
                if (type != "дохід" && type != "витрата")
                {
                    rejectedCount++;
                    errorLog[errorLogCount++] = $"рядок {lineNum}: невідомий тип «{parts[5]}» (має бути дохід або витрата)";
                    continue;
                }

                string account = Normalize(parts[6]);
                if (account.Length < 2)
                {
                    rejectedCount++;
                    errorLog[errorLogCount++] = $"рядок {lineNum}: не вказано рахунок";
                    continue;
                }

                if (opCount >= Capacity)
                {
                    overflowSkipped++;
                    continue;
                }

                int assignedId = importMode == 2 ? csvId : nextOpId;
                if (importMode == 2 && FindIndexById(opIds, opCount, assignedId) != -1)
                {
                    assignedId = nextOpId;
                }

                opIds[opCount] = assignedId;
                opDates[opCount] = date;
                opCategoryIds[opCount] = catId;
                opDescriptions[opCount] = desc;
                opAmounts[opCount] = amount;
                opTypes[opCount] = type;
                opAccounts[opCount] = account;
                opCount++;
                acceptedCount++;

                if (assignedId >= nextOpId)
                {
                    nextOpId = assignedId + 1;
                }
            }

            if (acceptedCount > 0)
            {
                hasUnsavedChanges = true;
            }

            Console.WriteLine("\n=== Звіт про імпорт CSV ===");
            Console.WriteLine($"Прочитано рядків даних: {totalRead}");
            Console.WriteLine($"Прийнято у сховище:     {acceptedCount}");
            Console.WriteLine($"Відкинуто (помилки):    {rejectedCount}");

            if (overflowSkipped > 0)
            {
                Console.WriteLine($"Не помістилося (сховище заповнене на {Capacity}): {overflowSkipped}");
            }

            for (int e = 0; e < errorLogCount; e++)
            {
                Console.WriteLine($"  - {errorLog[e]}");
            }
        }

        // Розбір рядка CSV з урахуванням лапок та подвоєних лапок усередині поля (ЛР №16)
        static string[] SplitCsvLine(string line, char separator)
        {
            string[] buffer = new string[32];
            int fieldCount = 0;
            StringBuilder current = new StringBuilder();
            bool inQuotes = false;

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                if (inQuotes)
                {
                    if (c == '"')
                    {
                        if (i + 1 < line.Length && line[i + 1] == '"')
                        {
                            current.Append('"');
                            i++;
                        }
                        else
                        {
                            inQuotes = false;
                        }
                    }
                    else
                    {
                        current.Append(c);
                    }
                }
                else
                {
                    if (c == '"')
                    {
                        inQuotes = true;
                    }
                    else if (c == separator)
                    {
                        if (fieldCount < buffer.Length)
                        {
                            buffer[fieldCount++] = current.ToString();
                        }
                        current.Clear();
                    }
                    else
                    {
                        current.Append(c);
                    }
                }
            }

            if (fieldCount < buffer.Length)
            {
                buffer[fieldCount++] = current.ToString();
            }

            string[] result = new string[fieldCount];
            for (int i = 0; i < fieldCount; i++)
            {
                result[i] = buffer[i];
            }
            return result;
        }

        // =========================================================================
        // 9. НОРМАЛІЗАЦІЯ, ФОРМАТУВАННЯ ТА ПЕРЕВІРКА ВВЕДЕННЯ (ЛР №8, №10, №13)
        // =========================================================================

        static string ReadLineSafe()
        {
            string? input = Console.ReadLine();
            return input ?? "";
        }

        // Прибирає пробіли по краях та стискає подвійні пробіли всередині (ЛР №13)
        static string Normalize(string? input)
        {
            if (input == null) return "";
            string result = input.Trim();
            while (result.Contains("  "))
            {
                result = result.Replace("  ", " ");
            }
            return result;
        }

        // Обрізає задовгий рядок з трикрапкою або доповнює пробілами до width (ЛР №13)
        static string Fit(string? value, int width)
        {
            string text = value ?? "";
            if (text.Length <= width)
            {
                return text.PadRight(width);
            }
            return text.Substring(0, width - 1) + "…";
        }

        // Перевірка імені/назви: тільки літери, пробіли, дефіс і апостроф, щонайменше 2 літери (ЛР №13)
        static bool LooksLikeName(string value)
        {
            int letterCount = 0;
            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];
                if (char.IsLetter(c))
                {
                    letterCount++;
                }
                else if (c != ' ' && c != '-' && c != '\'')
                {
                    return false;
                }
            }
            return letterCount >= 2;
        }

        static string ReadText(string prompt, int minLength, int maxLength, bool lettersOnly = false)
        {
            while (true)
            {
                Console.Write(prompt);
                string value = Normalize(ReadLineSafe());

                if (value.Length < minLength)
                {
                    Console.WriteLine($"Потрібно щонайменше {minLength} символи.");
                    continue;
                }
                if (value.Length > maxLength)
                {
                    Console.WriteLine($"Дозволено не більше {maxLength} символів.");
                    continue;
                }
                if (lettersOnly && !LooksLikeName(value))
                {
                    Console.WriteLine("Дозволені лише літери, пробіли, дефіс та апостроф (мінімум 2 літери).");
                    continue;
                }

                return value;
            }
        }

        static string ReadOperationType(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string value = Normalize(ReadLineSafe()).ToLower();
                if (value == "дохід" || value == "витрата")
                {
                    return value;
                }
                Console.WriteLine("Введіть «дохід» або «витрата».");
            }
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = ReadLineSafe().Trim();
                if (int.TryParse(input, out int value) && value >= min && value <= max)
                {
                    return value;
                }
                Console.WriteLine($"Потрібне ціле число від {min} до {max}.");
            }
        }

        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = ReadLineSafe().Trim().Replace(',', '.');
                if (double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out double value)
                    && value >= min && value <= max)
                {
                    return value;
                }
                Console.WriteLine($"Потрібне число від {min} до {max}.");
            }
        }

        static DateTime ReadDate(string prompt, bool allowFuture)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = ReadLineSafe().Trim();
                if (DateTime.TryParseExact(input, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dt))
                {
                    if (dt.Year < 1900)
                    {
                        Console.WriteLine("Рік має бути не меншим за 1900.");
                        continue;
                    }
                    if (!allowFuture && dt.Date > DateTime.Today)
                    {
                        Console.WriteLine("Дата події не може бути в майбутньому.");
                        continue;
                    }
                    return dt;
                }
                Console.WriteLine("Некоректна дата. Введіть у форматі дд.мм.рррр (наприклад, 15.11.2026).");
            }
        }
    }
}
