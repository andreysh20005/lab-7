internal class ListActions
{
    public static void RotateLeft<T>(List<T> list)
    {
        if (list == null || list.Count < 2)
        {
            return;
        }
        T first = list[0];
        list.Add(first);
        list.RemoveAt(0);
    }

    public static void RemoveWithEqualNeighbors<T>(LinkedList<T> list)
    {
        if (list.Count < 3)
        {
            if (list.Count == 2)
            {
                list.Clear();
            }
            return;
        }

        HashSet<LinkedListNode<T>> toRemove = new HashSet<LinkedListNode<T>>();
        LinkedListNode<T> first = list.First;
        LinkedListNode<T> last = list.Last;
        LinkedListNode<T> current = first;
        do
        {
            LinkedListNode<T> left = current.Previous ?? last;
            LinkedListNode<T> right = current.Next ?? first;

            if (EqualityComparer<T>.Default.Equals(left.Value, right.Value))
            {
                toRemove.Add(current);
            }

            current = current.Next;
        } while (current != null);

        foreach (LinkedListNode<T> node in toRemove)
        {
            list.Remove(node);
            if (list.Count < 3)
            {
                return;
            }
        }
    }

    public static void AnalyzeFurniture<T>(
        HashSet<T> allFactories,
        List<HashSet<T>> customerPurchases)
    {
        if (customerPurchases == null || customerPurchases.Count == 0)
        {
            Console.WriteLine("нет покупателей");
            return;
        }

        HashSet<T> allBought = new HashSet<T>(customerPurchases[0]);
        foreach (var purchase in customerPurchases)
        {
            allBought.IntersectWith(purchase);
        }

        HashSet<T> anyBought = new HashSet<T>();
        foreach (var purchase in customerPurchases)
        {
            anyBought.UnionWith(purchase);
        }

        HashSet<T> someBought = new HashSet<T>(anyBought);
        someBought.ExceptWith(allBought);

        HashSet<T> noneBought = new HashSet<T>(allFactories);
        noneBought.ExceptWith(anyBought);

        Console.WriteLine("Куплены всеми: " + string.Join(", ", allBought));
        Console.WriteLine("Куплены некоторыми: " + string.Join(", ", someBought));
        Console.WriteLine("Не куплены никем: " + string.Join(", ", noneBought));
    }
    public static void PrintDeafСonsonantLetters(string filePath)
    {
        if (!File.Exists(filePath) || string.IsNullOrEmpty(filePath))
        {
            Console.WriteLine("Файл не существует!");
            return;
        }

        HashSet<char> voicelessBase = new HashSet<char> { 'к', 'п', 'с', 'т', 'ф', 'х', 'ц', 'ч', 'ш', 'щ' };

        HashSet<char> inEveryOdd = null;   
        HashSet<char> inAllEvens = null;   

        int globalWordCounter = 1;

        foreach (string line in File.ReadLines(filePath))
        {
            string[] words = line.Split(new[] { ' ', ',', '.', '?', '!', '"', ':', ';' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (string w in words)
            {
                HashSet<char> currentWordChars = new HashSet<char>(w.ToLower());

                if (globalWordCounter % 2 != 0)
                {
                    if (inEveryOdd == null)
                    {
                        inEveryOdd = new HashSet<char>(currentWordChars);
                        inEveryOdd.IntersectWith(voicelessBase);
                    }
                    else
                    {
                        inEveryOdd.IntersectWith(currentWordChars);
                    }
                }
                else
                {
                    if (inAllEvens == null)
                    {
                        inAllEvens = new HashSet<char>(currentWordChars);
                    }
                    else
                    {
                        inAllEvens.IntersectWith(currentWordChars);
                    }
                }
                globalWordCounter++;
            }
        }

        if (inEveryOdd != null)
        {
            if (inAllEvens != null)
            {
                inEveryOdd.ExceptWith(inAllEvens);
            }

            if (inEveryOdd.Count > 0)
            {
                List<char> resultList = new List<char>(inEveryOdd);
                resultList.Sort();

                Console.WriteLine("Искомые буквы в алфавитном порядке:");
                foreach (char c in resultList)
                {
                    Console.Write(c + " ");
                }
                Console.WriteLine();
            }
            else
            {
                Console.WriteLine("Буквы, удовлетворяющие условию, не найдены.");
            }
        }
    }

    public static void PrintSourCreamInfo(string filePath)
    {
        if (!File.Exists(filePath) || string.IsNullOrEmpty(filePath))
        {
            Console.WriteLine("Файл не существует!");
            return;
            
        }
        Dictionary<string, int[]> info = new Dictionary<string, int[]>()
            {
                {"15", new int[] { 5001, 0 } },
                {"20", new int[] { 5001, 0 } },
                {"25", new int[] { 5001, 0 } },
            };
        using (StreamReader sr = new StreamReader(filePath))
        {
            int count = int.Parse(sr.ReadLine());


            for (int i = 0; i < count; i++)
            {
                string[] data = sr.ReadLine().Split();
                int price = int.Parse(data[3]);
                string fatnes = data[2];
                if (price < info[fatnes][0])
                {
                    info[fatnes][0] = price;
                    info[fatnes][1] = 1;
                }
                else if (price == info[fatnes][0])
                {
                    info[fatnes][1]++;
                }        
            }
        }
        Console.WriteLine($"{info["15"][1]} {info["20"][1]} {info["25"][1]}");
    }

    private static void GenerateSourCreamFile(string path, int count)
    {
        string[] firms = { "Prostokvashino", "Lenta", "Smetanin", "Vkusnoville", "Spar" };
        string[] streets = { "Mira", "Lenina", "Korolenko", "Sadovaya", "Pobedy" };
        string[] fatOptions = { "15", "20", "25" };
        Random rng = new Random();

        using (StreamWriter sw = new StreamWriter(path))
        {
            sw.WriteLine(count);
            for (int i = 0; i < count; i++)
            {
                string f = firms[rng.Next(firms.Length)];
                string s = streets[rng.Next(streets.Length)];
                string fat = fatOptions[rng.Next(fatOptions.Length)];
                int price = rng.Next(2000, 5001);
                sw.WriteLine($"{f} {s} {fat} {price}");
            }
        }
        Console.WriteLine("Файл успешно создан.");
    }

    private static void GenerateTextFile(string path, int wordCount)
    {
        string[] words = { "пекарь", "тесто", "шкаф", "щука", "степь", "хлеб", "цирк", "чаша", "флот", "сон" };
        Random rng = new Random();

        using (StreamWriter sw = new StreamWriter(path))
        {
            for (int i = 0; i < wordCount; i++)
            {
                sw.Write(words[rng.Next(words.Length)] + " ");
                if (i % 6 == 0 && i > 0) sw.WriteLine();
            }
        }
        Console.WriteLine("Файл успешно создан.");
    }

    public static bool Menu()
    {
        int count;
        string path;

        Console.WriteLine(@"
Выберите действие:
1 - Циклический сдвиг списка (RotateLeft)
2 - Удаление элементов с равными соседями (RemoveWithEqualNeighbors)
3 - Анализ покупок мебели (AnalyzeFurniture)
4 - Поиск глухих согласных в файле (PrintDeafСonsonantLetters)
5 - Анализ цен на сметану (PrintSourCreamInfo)
6 - Сгенерировать тестовый файл сметаны
7 - Сгенерировать тестовый файл с текстом
q - выход");

        string action = Console.ReadLine();
        switch (action)
        {
            case "q":
                return false;

            case "1":
                count = InputNum("Введите количество элементов для ручного ввода");
                List<string> list = ListInput(count);
                Console.WriteLine("Исходный список: " + string.Join(", ", list));
                RotateLeft(list);
                Console.WriteLine("После сдвига: " + string.Join(", ", list));
                break;

            case "2":
                count = InputNum("Введите количество элементов для ручного ввода");
                LinkedList<string> linked = LincedListInput(count);
                Console.WriteLine("До удаления: " + string.Join(", ", linked));
                RemoveWithEqualNeighbors(linked);
                Console.WriteLine("После (удалены те, у кого соседи равны): " + string.Join(", ", linked));
                break;

            case "3":
                // 1. Подготовка данных
                HashSet<string> allFactories = new HashSet<string> 
                { 
                    "Стул", "Стол", "Шкаф", "Диван", "Трюмо", "Полка"
                };

                List<HashSet<string>> customerPurchases = new List<HashSet<string>>
                {
                    new HashSet<string> { "Стул", "Стол", "Диван" },         
                    new HashSet<string> { "Стул", "Диван", "Полка" },         
                    new HashSet<string> { "Стул", "Диван", "Шкаф", "Стол" }  
                };

                Console.WriteLine($"Всего видов мебели на фабриках: {string.Join(", ", allFactories)}");
                for (int i = 0; i < customerPurchases.Count; i++)
                {
                    Console.WriteLine($"Покупатель {i + 1} купил: {string.Join(", ", customerPurchases[i])}");
                }

                AnalyzeFurniture(allFactories, customerPurchases);
                break;

            case "4":
                path = InputFilePath(false);
                try
                {
                    PrintDeafСonsonantLetters(path);
                }
                catch (Exception e)
                {
                    Console.WriteLine($"Ошибка при анализе текста: {e.Message}");
                }
                break;

            case "5":
                path = InputFilePath(false);
                try
                {
                    PrintSourCreamInfo(path);
                }
                catch (Exception e)
                {
                    Console.WriteLine($"Ошибка при анализе сметаны: {e.Message}");
                }
                break;

            case "6":
                count = InputNum("Введите количество записей о сметане:");
                path = InputFilePath(true);
                GenerateSourCreamFile(path, count);
                break;

            case "7":
                count = InputNum("Введите примерное количество слов в тексте:");
                path = InputFilePath(true);
                GenerateTextFile(path, count);
                break;

            default:
                Console.WriteLine($"Неопознанная команда '{action}'");
                break;
        }
        return true;
    }

    public static int InputNum(string messange)
    {
        bool ok = false;
        int count = 0;
        while (!ok)
        {
            Console.WriteLine(messange);
            ok = int.TryParse(Console.ReadLine(), out count);
            if (!ok || count < 1)
            {
                Console.WriteLine("не натуральное число!");
                ok = false;
            }
        }
        return count;
    }
    public static string InputFilePath(bool isCreateNew = false)
    {
        while (true)
        {
            string fileName;
            if (!isCreateNew)
            {
                Console.WriteLine("введите название файла:");
            }
            else
            {
                Console.WriteLine("введите название нового файла:");

            }
            fileName = Console.ReadLine();
            try
            {
                CheckFilePath(fileName, isCreateNew);
                return fileName;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }

    public static void CheckFilePath(string filePath, bool isCreateNew)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException("Путь к файлу не может быть пустым или содержать только пробелы.");
        }

        if (isCreateNew)
        {
            if (File.Exists(filePath))
            {
                Console.WriteLine("Внимание: Файл перезаписан!");
            }
        }
        else
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"Файл не найден по пути: {filePath}");
            }
        }
    }

    public static List<string> ListInput(int count)
    {
        List<string> list = new List<string>();
        for (int i = 0; i < count; i++)
        {
            Console.WriteLine("введите элемент (строка):");
            list.Add(Console.ReadLine());
        }
        return list;
    }

    public static LinkedList<string> LincedListInput(int count)
    {
        LinkedList<string> list = new LinkedList<string>();
        for (int i = 0; i < count; i++)
        {
            Console.WriteLine("введите элемент(строка)");
            list.AddLast(Console.ReadLine());
        }
        return list;
    }
}

