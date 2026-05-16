using System;
using System.Linq;
using System.Reflection;
using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.Unicode;

        if (DateTime.Now.DayOfWeek == DayOfWeek.Sunday)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Сьогодні неділя! Програма відпочиває))");
            Console.ResetColor();
            return;
        }

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("Ласкаво просимо до симулятора зустрічей!");
        Console.WriteLine("Натисніть Enter, щоб згенерувати пару. Для виходу натисніть 'Q' або 'F10'.\n");

        Random rnd = new Random();
        
        Type[] allTypes = { typeof(Student), typeof(Botan), typeof(Girl), typeof(PrettyGirl), typeof(SmartGirl) };
        string[] maleNames = { "Ігор", "Юрій", "Сергій", "Олександр", "Максим", "Іван", "Володимир", "Артем", "Макар", "Матвій" };
        string[] femaleNames = { "Вікторія", "Інна", "Жанна", "Анна", "Марія", "Олена", "Катерина", "Софія", "Марина", "Вероніка" };

        while (true)
        {
            Type t1 = allTypes[rnd.Next(allTypes.Length)];
            Type t2 = allTypes[rnd.Next(allTypes.Length)];

            bool isT1Male = t1 == typeof(Student) || t1 == typeof(Botan);
            bool isT2Male = t2 == typeof(Student) || t2 == typeof(Botan);

            string name1 = isT1Male ? maleNames[rnd.Next(maleNames.Length)] : femaleNames[rnd.Next(femaleNames.Length)];
            string name2 = isT2Male ? maleNames[rnd.Next(maleNames.Length)] : femaleNames[rnd.Next(femaleNames.Length)];

            Human h1 = (Human)Activator.CreateInstance(t1, name1)!;
            Human h2 = (Human)Activator.CreateInstance(t2, name2)!;

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine(new string('-', 50));
            Console.WriteLine($"Зустрілися: [{h1.GetType().Name}] {h1.Name}  та  [{h2.GetType().Name}] {h2.Name}");

            try
            {
                IHasName? result = Couple(h1, h2);

                if (result != null)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("\nСимпатія виявилася взаємною! З'явився новий об'єкт!");
                    Console.WriteLine($"   Тип:  {result.GetType().Name}");
                    Console.WriteLine($"   Ім'я: {result.Name}");

                    PropertyInfo? patProp = result.GetType().GetProperty("Patronymic");
                    if (patProp != null)
                    {
                        string patronymic = (string)patProp.GetValue(result)!;
                        Console.WriteLine($"   По батькові: {patronymic}");
                    }
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("\nНа жаль, симпатія не взаємна. Розходимось(");
                }
            }
            catch (SameSexException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\nПомилка: {ex.Message}");
            }

            Console.ResetColor();
            Console.WriteLine("\n[Enter - наступна пара | Q або F10 - вихід]");
            
            ConsoleKey key;
            while (true)
            {
                key = Console.ReadKey(true).Key;

                if (key == ConsoleKey.Enter || key == ConsoleKey.Q || key == ConsoleKey.F10)
                {
                    break;
                }

                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("Ви натиснули не ту кнопку! Використовуйте Enter для продовження або Q / F10 для виходу.");
                Console.ResetColor();
            }

            if (key == ConsoleKey.Q || key == ConsoleKey.F10)
            {
                break;
            }
        }
    }

    public static IHasName? Couple(Human p1, Human p2)
    {
        bool isP1Male = p1 is Student || p1 is Botan;
        bool isP2Male = p2 is Student || p2 is Botan;

        if (isP1Male == isP2Male)
        {
            throw new SameSexException();
        }

        Random rnd = new Random();

        object[] attributes1 = p1.GetType().GetCustomAttributes(typeof(CoupleAttribute), false);
        CoupleAttribute? attr1 = null;
        var enumerator1 = attributes1.GetEnumerator();
        while (enumerator1.MoveNext())
        {
            CoupleAttribute a = (CoupleAttribute)enumerator1.Current;
            if (a.Pair == p2.GetType().Name)
            {
                attr1 = a;
                break;
            }
        }

        object[] attributes2 = p2.GetType().GetCustomAttributes(typeof(CoupleAttribute), false);
        CoupleAttribute? attr2 = null;
        var enumerator2 = attributes2.GetEnumerator();
        while (enumerator2.MoveNext())
        {
            CoupleAttribute a = (CoupleAttribute)enumerator2.Current;
            if (a.Pair == p1.GetType().Name)
            {
                attr2 = a;
                break;
            }
        }

        bool likes1 = false;
        bool likes2 = false;

        ConsoleColor colorP1 = isP1Male ? ConsoleColor.Cyan : ConsoleColor.Magenta;
        ConsoleColor colorP2 = isP2Male ? ConsoleColor.Cyan : ConsoleColor.Magenta;

        if (attr1 != null)
        {
            likes1 = rnd.NextDouble() <= attr1.Probability;
            Console.ForegroundColor = likes1 ? colorP1 : ConsoleColor.Red;
            Console.WriteLine($"   -> {p1.Name} каже: {(likes1 ? "Ти мені подобаєшся!" : "Ти мені не подобаєшся!")}");
        }

        if (attr2 != null)
        {
            likes2 = rnd.NextDouble() <= attr2.Probability;
            Console.ForegroundColor = likes2 ? colorP2 : ConsoleColor.Red;
            Console.WriteLine($"   -> {p2.Name} каже: {(likes2 ? "Ти мені подобаєшся!" : "Ти мені не подобаєшся!")}");
        }

        if (likes1 && likes2 && attr1 != null)
        {
            string childName = "Невідомо";
            
            MethodInfo[] methods = p2.GetType().GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);
            
            foreach (MethodInfo method in methods)
            {
                if (method.ReturnType == typeof(string) && !method.IsSpecialName)
                {
                    try
                    {
                        childName = (string)method.Invoke(p2, null)!;
                        break;
                    }
                    catch (TargetParameterCountException)
                    {
                        Console.ForegroundColor = ConsoleColor.DarkYellow;
                        Console.WriteLine($"   Знайдено метод '{method.Name}', але він вимагає параметрів. Шукаємо далі...");
                    }
                }
            }

            Type childType = Type.GetType(attr1.ChildType)!;
            if (childType != null)
            {
                IHasName childObj = (IHasName)Activator.CreateInstance(childType, childName)!;

                PropertyInfo? patronymicProp = childType.GetProperty("Patronymic");
                if (patronymicProp != null)
                {
                    Human father = isP1Male ? p1 : p2;
                    bool isChildMale = attr1.ChildType == "Student" || attr1.ChildType == "Botan";

                    string suffix = isChildMale ? "ович" : "івна";
                    string patronymic = father.Name + suffix;
                    
                    patronymicProp.SetValue(childObj, patronymic);
                }

                return childObj;
            }
        }

        return null;
    }
}