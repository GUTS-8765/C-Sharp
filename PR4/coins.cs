using System;

SolveCoins(new int[] { 1, 3, 4 }, 6);
SolveCoins(new int[] { 1, 5, 6 }, 10);

static void SolveCoins(int[] coins, int target)
{
    int greedyCount = GreedyCoins(coins, target);
    int exactCount = ExactCoins(coins, target);
    Console.WriteLine($"Монеты [{string.Join(", ", coins)}], сумма {target}: " +
                      $"жадный = {greedyCount} мон., точный перебор = {exactCount} мон. " +
                      $"(промах: +{greedyCount - exactCount} мон.)");
}

static int GreedyCoins(int[] coins, int rem)
{
    int count = 0;
    while (rem > 0)
    {
        int bestCoin = 0;
        for (int i = 0; i < coins.Length; i++)
            if (coins[i] <= rem && coins[i] > bestCoin)
                bestCoin = coins[i];
        rem -= bestCoin;
        count++;
    }
    return count;
}

static int ExactCoins(int[] coins, int rem)
{
    if (rem == 0) return 0;
    int minCoins = int.MaxValue;
    for (int i = 0; i < coins.Length; i++)
    {
        if (coins[i] <= rem)
        {
            int res = ExactCoins(coins, rem - coins[i]);
            if (res != int.MaxValue && res + 1 < minCoins)
                minCoins = res + 1;
        }
    }
    return minCoins;
}
