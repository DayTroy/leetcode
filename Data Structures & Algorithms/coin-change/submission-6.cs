public class Solution {
    public int CoinChange(int[] coins, int amount) {
        Dictionary<int, int> memo = new();
        int res = DFS(coins, amount, memo);
        return res == int.MaxValue ? -1 : res;
    }

    public int DFS(int[] coins, int remaining, Dictionary<int, int> memo) {
        if (remaining == 0) return 0;
        if (remaining < 0) return -1;

        if (memo.ContainsKey(remaining)) return memo[remaining];

        int minCoins = int.MaxValue;
        foreach (int coin in coins) {
            int sub = DFS(coins, remaining - coin, memo);
            if (sub != -1) {
                minCoins = Math.Min(minCoins, 1 + sub);
            }
        }
        int res = minCoins == int.MaxValue ? -1 : minCoins;
        memo[remaining] = res;
        return res;
    }
}
