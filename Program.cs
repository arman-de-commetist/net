using System;

#region ===== ЗАДАНИЕ 1: Money + Product =====

class Money
{
    public int Whole { get; private set; }   // целая часть (доллары)
    public int Cents { get; private set; }   // копейки/центы

    public Money(int whole, int cents)
    {
        Set(whole, cents);
    }

    public void Set(int whole, int cents)
    {
        if (cents >= 100)
        {
            whole += cents / 100;
            cents %= 100;
        }

        Whole = whole;
        Cents = cents;
    }

    public void Print()
    {
        Console.WriteLine($"{Whole},{Cents:00}");
    }

    public double ToDouble()
    {
        return Whole + Cents / 100.0;
    }
}

class Product
{
    public string Name { get; set; }
    public Money Price { get; set; }

    public Product(string name, Money price)
    {
        Name = name;
        Price = price;
    }

    public void ReducePrice(double amount)
    {
        double newPrice = Price.ToDouble() - amount;
        if (newPrice < 0) newPrice = 0;

        int whole = (int)newPrice;
        int cents = (int)((newPrice - whole) * 100);

        Price.Set(whole, cents);
    }

    public void Print()
    {
        Console.Write($"{Name} -> ");
        Price.Print();
    }
}

#endregion

#region ===== ЗАДАНИЕ 2: Устройства =====

class Device
{
    protected string Name;
    protected string Description;

    public Device(string name, string desc)
    {
        Name = name;
        Description = desc;
    }

    public virtual void Sound()
    {
        Console.WriteLine("...");
    }

    public void Show()
    {
        Console.WriteLine("Устройство: " + Name);
    }

    public void Desc()
    {
        Console.WriteLine("Описание: " + Description);
    }
}

class Kettle : Device
{
    public Kettle() : base("Чайник", "Нагревает воду") { }

    public override void Sound()
    {
        Console.WriteLine("Чайник: свистит");
    }
}

class Microwave : Device
{
    public Microwave() : base("Микроволновка", "Разогревает еду") { }

    public override void Sound()
    {
        Console.WriteLine("Микроволновка: гудит");
    }
}

class Car : Device
{
    public Car() : base("Автомобиль", "Перевозит людей") { }

    public override void Sound()
    {
        Console.WriteLine("Автомобиль: бип-бип");
    }
}

class Steamship : Device
{
    public Steamship() : base("Пароход", "Плывёт по воде") { }

    public override void Sound()
    {
        Console.WriteLine("Пароход: ту-тууу");
    }
}

#endregion

#region ===== ЗАДАНИЕ 3: Музыкальные инструменты =====

class Instrument
{
    protected string Name;
    protected string Description;

    public Instrument(string name, string desc)
    {
        Name = name;
        Description = desc;
    }

    public virtual void Sound()
    {
        Console.WriteLine("звук...");
    }

    public void Show() => Console.WriteLine(Name);

    public void Desc() => Console.WriteLine(Description);

    public virtual void History()
    {
        Console.WriteLine("История неизвестна");
    }
}

class Violin : Instrument
{
    public Violin() : base("Скрипка", "Струнный инструмент") { }

    public override void Sound()
    {
        Console.WriteLine("Скрипка: виу-виу");
    }

    public override void History()
    {
        Console.WriteLine("Скрипка появилась в XVI веке");
    }
}

class Trombone : Instrument
{
    public Trombone() : base("Тромбон", "Духовой инструмент") { }

    public override void Sound()
    {
        Console.WriteLine("Тромбон: тууу-таа");
    }

    public override void History()
    {
        Console.WriteLine("Тромбон появился в XV веке");
    }
}

class Ukulele : Instrument
{
    public Ukulele() : base("Укулеле", "Гавайская гитара") { }

    public override void Sound()
    {
        Console.WriteLine("Укулеле: дзынь-дзынь");
    }

    public override void History()
    {
        Console.WriteLine("Укулеле появилась на Гавайях");
    }
}

class Cello : Instrument
{
    public Cello() : base("Виолончель", "Большой струнный инструмент") { }

    public override void Sound()
    {
        Console.WriteLine("Виолончель: гууум");
    }

    public override void History()
    {
        Console.WriteLine("Виолончель появилась в XVI веке");
    }
}

abstract class Worker
{
    public abstract void Print();
}

class President : Worker
{
    public override void Print()
    {
        Console.WriteLine("Президент: управляет компанией");
    }
}

class Security : Worker
{
    public override void Print()
    {
        Console.WriteLine("Охранник: обеспечивает безопасность");
    }
}

class Manager : Worker
{
    public override void Print()
    {
        Console.WriteLine("Менеджер: управляет процессами");
    }
}

class Engineer : Worker
{
    public override void Print()
    {
        Console.WriteLine("Инженер: разрабатывает системы");
    }
}

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n===== МЕНЮ =====");
            Console.WriteLine("1 - Money + Product");
            Console.WriteLine("2 - Устройства");
            Console.WriteLine("3 - Музыкальные инструменты");
            Console.WriteLine("4 - Работники");
            Console.WriteLine("0 - Выход");
            Console.Write("Выбор: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    TestMoney();
                    break;

                case "2":
                    TestDevices();
                    break;

                case "3":
                    TestInstruments();
                    break;

                case "4":
                    TestWorkers();
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Неверный выбор!");
                    break;
            }
        }
    }

    static void TestMoney()
    {
        Money m = new Money(10, 50);
        Product p = new Product("Яблоко", m);

        p.Print();
        p.ReducePrice(2.30);
        Console.WriteLine("После скидки:");
        p.Print();
    }

    static void TestDevices()
    {
        Device[] devices =
        {
            new Kettle(),
            new Microwave(),
            new Car(),
            new Steamship()
        };

        foreach (var d in devices)
        {
            d.Show();
            d.Sound();
            d.Desc();
            Console.WriteLine();
        }
    }

    static void TestInstruments()
    {
        Instrument[] instruments =
        {
            new Violin(),
            new Trombone(),
            new Ukulele(),
            new Cello()
        };

        foreach (var i in instruments)
        {
            i.Show();
            i.Sound();
            i.Desc();
            i.History();
            Console.WriteLine();
        }
    }

    static void TestWorkers()
    {
        Worker[] workers =
        {
            new President(),
            new Security(),
            new Manager(),
            new Engineer()
        };

        foreach (var w in workers)
        {
            w.Print();
        }
    }
}

#endregion
