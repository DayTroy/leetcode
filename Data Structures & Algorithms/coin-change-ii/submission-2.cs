public class Solution {
    public int Change(int amount, int[] coins) {
        Dictionary<(int, int), int> memo = new();
        return DP(0, coins, amount, memo);
    }

    public int DP(int i, int[] coins, int remaining, Dictionary<(int, int), int> memo) {
        if (i >= coins.Length || remaining < 0) return 0;
        if (remaining == 0) return 1;
        if (memo.ContainsKey((i, remaining))) return memo[(i, remaining)];

        int res = 0;
        for (int j = i; j < coins.Length; j++) {
            res += DP(j, coins, remaining - coins[j], memo);
            memo[(i, remaining)] = res;
        }
        return res;
    }
}
