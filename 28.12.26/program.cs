Rental bike = new Rental();
Console.WriteLine(bike.Cost(3));
Console.WriteLine(bike.Cost(0));
Console.WriteLine(bike.Cost(-2));
Console.WriteLine(bike.Cost(1));

Console.WriteLine(bike.Cost(3, true));
Console.WriteLine(bike.Cost(3, false));
Console.WriteLine(bike.Cost(0, true));
Console.WriteLine(bike.Cost(2, true));

Rental eBike = new ElectricRental();
Console.WriteLine(eBike.Cost(3));
Console.WriteLine(eBike.Cost(3, true));
Console.WriteLine(eBike.Cost(-1));
Console.WriteLine(eBike.Cost(-1, true));

Console.WriteLine();

Rental[] tariffs = { new Rental(), new ElectricRental(), new ChildRental() };
int[] durations = { -1, 0, 1, 3 };

Console.WriteLine($"{"Часы",5} {"Обычный",10} {"Со шлемом",11} {"Электро",10} {"Со шлемом",11} {"Детский",10} {"Со шлемом",11}");
foreach (int hours in durations)
{
    Console.Write($"{hours,5}");
    foreach (Rental tariff in tariffs)
    {
        Console.Write($"{tariff.Cost(hours),10} {tariff.Cost(hours, true),11}");
    }
    Console.WriteLine();
}

Console.WriteLine();

Receipt first = new Receipt(tariffs[0].Cost(3, true));
Receipt second = new Receipt(tariffs[1].Cost(1));
Receipt total = first + second;

Console.WriteLine($"Первый чек     {first.Amount}");
Console.WriteLine($"Второй чек     {second.Amount}");
Console.WriteLine($"Общая сумма    {total.Amount}");

class Rental
{
    public virtual int Cost(int hours)
    {
        if (hours <= 0)
        {
            return 0;
        }
        return hours * 120;
    }

    public int Cost(int hours, bool helmet)
    {
        if (hours <= 0)
        {
            return 0;
        }
        int total = Cost(hours);
        if (helmet)
        {
            total += 50;
        }
        return total;
    }
}

class ElectricRental : Rental
{
    public override int Cost(int hours)
    {
        if (hours <= 0)
        {
            return 0;
        }
        return base.Cost(hours) + hours * 40;
    }
}

class ChildRental : Rental
{
    public override int Cost(int hours)
    {
        if (hours <= 0)
        {
            return 0;
        }
        return 90 + (hours - 1) * 60;
    }
}

class Receipt
{
    public int Amount { get; }

    public Receipt(int amount)
    {
        Amount = amount;
    }

    public static Receipt operator +(Receipt a, Receipt b)
    {
        return new Receipt(a.Amount + b.Amount);
    }
}
