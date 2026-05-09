using System.Xml.Serialization;

public class FileActions
{
    public struct ToyInfo
    {
        public string Name;
        public float Price;
        public int MinAge;
        public int MaxAge;
        
        public ToyInfo(string name, float price, int minAge, int maxAge)
        {
            Name = name;
            Price = price;
            MinAge = minAge;
            MaxAge = maxAge;
        }
    }


    private static readonly string[] Adjectives = 
    {
        "Быстрый", "Мягкий", "Космический", "Летающий", "Железный",
        "Прыгающий", "Веселый", "Грозный", "Золотой", "Танцующий"
    };
    private static readonly string[] Nouns = 
    {
        "Робот", "Мишка", "Грузовик", "Дракон", "Заяц",
        "Вертолет", "Кот", "Слоник", "Поезд", "Солдатик"
    };

    private static Random _random = new Random();
    private static string GetRandomToyName()
    {
        string adj = Adjectives[_random.Next(Adjectives.Length)];
        string noun = Nouns[_random.Next(Nouns.Length)];
        return $"{adj} {noun}";
    }

    public static List<ToyInfo> CreateRandToyInfo(int count)
    {
        List<ToyInfo> list = new List<ToyInfo>();
        Random rnd = new Random();
        string name;
        float price  ;
        int minAge;
        int maxAge;
        for (int i = 0; i<count; i++)
        {
            name = GetRandomToyName();
            price = rnd.Next(1, 10000000)/100;
            minAge = rnd.Next(0, 20);
            maxAge = rnd.Next(minAge, minAge+20);
            list.Add(new ToyInfo(name, price, minAge, maxAge));
        }
        return list;
    }
    public static void SaveToyInfoInXML(string fileName, List<ToyInfo> list)
    {
        XmlSerializer serializer = new XmlSerializer(typeof(List<ToyInfo>));
        using (StreamWriter sw = new StreamWriter(fileName))
        {
            serializer.Serialize(sw, list);
        }
        Console.WriteLine($"Файл {fileName} сохранён. {list.Count} элементов записано");
    }

    public static void FindMaxPriceToys(string xmlFileName, int k)
    {
        XmlSerializer serializer = new XmlSerializer (typeof(List<ToyInfo>));
        List<ToyInfo> list = new List<ToyInfo>();
        using (StreamReader sr = new StreamReader(xmlFileName))
        {
            list = (List<ToyInfo>)serializer.Deserialize(sr);
        }
        float max = -1000;
        for (int i = 0; i < list.Count; i++)
        {
            if (list[i].Price > max)
            {
                max = list[i].Price;
            }
        }
        Console.WriteLine($"MAX PRICE = {max}");
        for (int i = 0; i < list.Count; i++)
        {
            if (list[i].Price+k >= max)
            {
                Console.WriteLine($"{list[i].Name}, price = {list[i].Price}");
            }
        }
    }
    public static void RandomNumFile(int count, string newFilePath)
    {
        
        using (StreamWriter file = new StreamWriter(newFilePath))
        {
            Random rand = new Random();
            for (int i = 0; i < count; i++)
            {
                file.WriteLine(rand.Next(-100, 100).ToString());
            }
        }
    }
    public static void RandomNumFile(int count, string newFilePath, bool numsInString)
    {
        if (!numsInString)
        {
            RandomNumFile(count, newFilePath);
        }
        else
        {
            CheckFilePath(newFilePath, true);
            Random rand = new Random();
            StreamWriter file = new StreamWriter(newFilePath);
            using (file)
            {
                for (int i = 0; i < count; i++)
                {
                    file.Write(rand.Next(-100, 100).ToString() + " ");
                    if (rand.Next(0, 10) % 2 == 0)
                    {
                        file.Write("\n");
                    }
                }
            }
        }
    }


    public static int CountMaxElem(string filePath)
    {
        int max = int.MinValue;
        int count = 0;
        int num;
        foreach (string line in File.ReadLines(filePath))
        {
            if (int.TryParse(line, out num))
            {
                if (num == max)
                {
                    count++;
                }
                else if (num > max)
                {
                    max = num;
                    count = 1;
                }

            }
            else
            {
                throw new InvalidOperationException("not a integer number!");
            }
        }
        return count;
    }

    public static int CountEven(string filePath)
    {
        int count = 0;
        string[] pure_nums;
        int num;
        foreach (string line in File.ReadLines(filePath))
        {
            pure_nums = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < pure_nums.Length; i++)
            {

                if (int.TryParse(pure_nums[i], out num))
                {
                    if (num % 2 == 0)
                    {
                        count++;
                    }
                }
                else
                {
                    throw new InvalidOperationException("not a integer number!");
                }
            }
        }
        return count;
    }

    public static int GetBinDifference(string filePath)
    {
        int min = 1000;
        int max = -100;
        int b;
        using (BinaryReader file = new BinaryReader(File.Open(filePath, FileMode.Open)))
        {
            if (file.BaseStream.Length == 0)
            {
                return 0;
            }
            while (file.BaseStream.Position < file.BaseStream.Length)
            {
                b = file.ReadByte();  
                if (b > max)
                {
                    max = b;
                }
                if (b < min)
                {
                    min = b;
                }
            }
        }
        return (int)max - (int)min;   
    }

    public static int CopyString(string filePath, string newFilePath, string key)
    {
        int count = 0;
        using (StreamWriter file = new StreamWriter(newFilePath))
        {
            foreach (string line in File.ReadLines(filePath))
            {
                if (line.Contains(key))
                {
                    file.WriteLine(line);
                    count++;
                }
            }
        }
        return count;
    }



    public static void PrintFile(string filePath)
    {
        Console.WriteLine($"FILE: {filePath}");
        int count = 0;
        foreach (string line in File.ReadLines(filePath))
        {
            Console.WriteLine($"{line}");
            count++;
            if (count>100)
            {
                Console.WriteLine("...");
                break;
            }
        }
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

    public static bool Menu()
    {
        
        int count;
        string path;
        Console.WriteLine(@"выберите действие:
1 - создать файл (каждое число с новой строки)
2 - создать файл (в одной строке несколько чисел)
3 - создать файл с информацией об игрушках
4 - подсчитать макс. элементы
5 - вычислить кол-во чётных элементов
6 - копировать строки по шаблону
7 - разность max и min в бинарном файле
8 - названия дорогих игрушек
q - выход");
        string action = Console.ReadLine();
        switch (action)
        {
            case "q":
                return false;
            case "1":
                count = InputNum("введите целое число" +
                    " - количество элементов");
                path = InputFilePath(true);
                RandomNumFile(count, path);
                break;

            case "2":
                count = InputNum("введите целое число" +
                    " - количество элементов");
                path = InputFilePath(true);
                RandomNumFile(count, path, true);
                break;

            case "3":
                count = InputNum("введите целое число" +
                    " - количество элементов");
                path = InputFilePath(true);
                var data = CreateRandToyInfo(count);
                SaveToyInfoInXML(path, data);
                break;

            case "4":
                path = InputFilePath(false);
                try
                {
                    Console.WriteLine($"максимальных элементов в файле:" +
                        $"{CountMaxElem(path)}");
                }
                catch (Exception e) 
                {
                    Console.WriteLine(e);
                }
                break;

            case "5":
                path = InputFilePath(false);
                try
                {
                    Console.WriteLine($"чётных элементов в файле:" +
                        $" {CountEven(path)}");
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                }
                break;

            case "6":
                Console.WriteLine("задайте комбинацию символов" +
                    " для поиска в файле");
                string key = Console.ReadLine();
                path = InputFilePath(false);
                string path2 = InputFilePath(true);
                try
                {
                    Console.WriteLine($"перенесено строк: " +
                        $"{CopyString(path, path2, key)}");
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                }
                break;

            case "7":
                path = InputFilePath(false);
                try
                {

                Console.WriteLine($"разница между максимальным" +
                    $" и минимальными элементами: " +
                    $"{GetBinDifference(path)}");
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                }
                break;

            case "8":
                count = InputNum("введите значение k" +
                    " - величину, на которую может отличаться цена");
                path = InputFilePath();
                try
                {
                FindMaxPriceToys(path, count);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                }
                break;

            default:
                Console.WriteLine($"неопознанная команда '{action}'");
                break;
        }
        return true;
    }
}

