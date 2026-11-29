public class Solution {
    public int CoinChange(int[] coins, int amount) {
        Dictionary<int, int> memo = new();
        int result = DP(coins, amount, memo);
        return result == int.MaxValue ? -1 : result;
    }

    public int DP(int[] coins, int remaining, Dictionary<int, int> memo) {
        if (remaining == 0) return 0;
        if (remaining < 0) return -1;

        if (memo.ContainsKey(remaining)) return memo[remaining];
    
        int minCoins = int.MaxValue;
        foreach (int coin in coins) {
            int sub = DP(coins, remaining - coin, memo);
            if (sub != -1) {
                minCoins = Math.Min(minCoins, sub + 1);
            }
        }
        int res = minCoins == int.MaxValue ? -1 : minCoins;
        memo[remaining] = res;
        return res;
    }
}
