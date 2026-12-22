using System;
using System.Diagnostics;

int n = 22;
int capacity = 100;
int[] seeds = { 11, 22, 33, 44, 55 };
int[] weights = new int[n];
int[] prices = new int[n];

string line = new string('-', 95);
Console.WriteLine(line);
Console.WriteLine($"| {"Зерно",5} | {"Перебор",8} | {"Жадн. кг",9} | {"%",6} | {"Жадн. цена",10} | {"%",6} | {"Жадн. вес",9} | {"%",6} | {"Время, мс",9} |");
Console.WriteLine(line);

foreach (int seed in seeds)
{
    Random rnd = new Random(seed);
    for (int i = 0; i < n; i++)
    {
        weights[i] = rnd.Next(5, 30);
        prices[i] = rnd.Next(50, 500);
    }

    var sw = Stopwatch.StartNew();
    int best = BestBrute(0, capacity);
    sw.Stop();

    int byRatio = Greedy(0);
    int byPrice = Greedy(1);
    int byWeight = Greedy(2);

    string pRatio = $"{Math.Round(100.0 * byRatio / best, 1):F1}%";
    string pPrice = $"{Math.Round(100.0 * byPrice / best, 1):F1}%";
    string pWeight = $"{Math.Round(100.0 * byWeight / best, 1):F1}%";

    Console.WriteLine($"| {seed,5} | {best,8} | {byRatio,9} | {pRatio,6} | {byPrice,10} | {pPrice,6} | {byWeight,9} | {pWeight,6} | {sw.ElapsedMilliseconds,9} |");
}

Console.WriteLine(line);

int BestBrute(int i, int free)
{
    if (i == n) return 0;
    int skip = BestBrute(i + 1, free);
    int take = 0;
    if (weights[i] <= free)
        take = prices[i] + BestBrute(i + 1, free - weights[i]);
    return take > skip ? take : skip;
}

int Greedy(int mode)
{
    int[] order = new int[n];
    for (int i = 0; i < n; i++) order[i] = i;

    for (int a = 0; a < n - 1; a++)
        for (int b = a + 1; b < n; b++)
        {
            bool shouldSwap = false;
            if (mode == 0)
            {
                double keyB = (double)prices[order[b]] / weights[order[b]];
                double keyA = (double)prices[order[a]] / weights[order[a]];
                shouldSwap = keyB > keyA;
            }
            else if (mode == 1)
            {
                shouldSwap = prices[order[b]] > prices[order[a]];
            }
            else if (mode == 2)
            {
                shouldSwap = weights[order[b]] < weights[order[a]];
            }

            if (shouldSwap)
            {
                int t = order[a];
                order[a] = order[b];
                order[b] = t;
            }
        }

    int total = 0;
    int free = capacity;
    for (int i = 0; i < n && free > 0; i++)
        if (weights[order[i]] <= free)
        {
            total += prices[order[i]];
            free -= weights[order[i]];
        }
    return total;
}
