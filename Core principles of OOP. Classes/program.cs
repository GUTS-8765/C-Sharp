Console.WriteLine("=== Задание 1. Товары склада ===");
Product tea = new Product();
tea.Name = "Чай";
tea.Price = 180;
tea.Stock = 25;

Product coffee = new Product();
coffee.Name = "Кофе";
coffee.Price = 450;

tea.Show();
coffee.Show();

Console.WriteLine("\n=== Задание 2. Счётчик ===");
Counter counter = new Counter();
counter.Increase(5);
counter.Increase(3);
Console.WriteLine(counter.Value);

counter.Reset();
Console.WriteLine(counter.Value);

Console.WriteLine("\n=== Задание 3. Банковский счёт ===");
Account account = new Account();
account.Owner = "Иван";

account.Deposit(1000);
account.Show();

account.Withdraw(300);
account.Show();

account.Withdraw(5000);
account.Show();

account.Deposit(-100);
account.Show();

Console.WriteLine("\n=== Задание 3 (дополнительно). Перевод между счетами ===");
Account maria = new Account();
maria.Owner = "Мария";
maria.Deposit(500);

account.Transfer(maria, 250);
account.Show();
maria.Show();

account.Transfer(maria, 10000);
account.Show();
maria.Show();

Console.WriteLine("\n=== Задание 4. Цена с проверкой ===");
tea.SetPrice(-50);
tea.SetPrice(250000);
tea.SetPrice(220);
tea.Show();

Console.WriteLine("\n=== Задание 5. Сравнение товаров ===");
Console.WriteLine(tea.IsCheaper(coffee));
Console.WriteLine(coffee.IsCheaper(tea));

class Product
{
    public string Name;
    public int Price;
    public int Stock;

    public void SetPrice(int newPrice)
    {
        if (newPrice <= 0 || newPrice > 100000)
        {
            Console.WriteLine("Цена должна быть от 1 до 100000 руб");
            return;
        }
        Price = newPrice;
    }

    public bool IsCheaper(Product other)
    {
        return Price < other.Price;
    }

    public void Show()
    {
        Console.WriteLine($"{Name}: {Price} руб, на складе {Stock} шт");
    }
}

class Counter
{
    public int Value;

    public void Increase(int step)
    {
        Value = Value + step;
    }

    public void Reset()
    {
        Value = 0;
    }
}

class Account
{
    public string Owner;
    public int Balance;

    public void Deposit(int amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Сумма должна быть положительной");
            return;
        }
        Balance = Balance + amount;
    }

    public void Withdraw(int amount)
    {
        if (amount > Balance)
        {
            Console.WriteLine("Недостаточно средств");
            return;
        }
        Balance = Balance - amount;
    }

    public void Transfer(Account other, int amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Сумма перевода должна быть положительной");
            return;
        }
        if (amount > Balance)
        {
            Console.WriteLine("Недостаточно средств для перевода");
            return;
        }

        Balance = Balance - amount;
        other.Balance = other.Balance + amount;
    }

    public void Show()
    {
        Console.WriteLine($"Счёт {Owner}: баланс {Balance} руб");
    }
}
