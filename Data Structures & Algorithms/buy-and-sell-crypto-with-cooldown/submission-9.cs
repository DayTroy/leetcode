public class Solution {
    public int MaxProfit(int[] prices) {
        Dictionary<(int, bool), int> memo = new();
        return DP(prices, 0, memo, false);
    }

    public int DP(int[] prices, int i, Dictionary<(int, bool), int> memo, bool holding) {
        if (i >= prices.Length) return 0;

        if (memo.ContainsKey((i, holding))) return memo[(i, holding)];

        int profit;
        if (holding) {
            profit = Math.Max(
                prices[i] + DP(prices, i + 2, memo, false),
                DP(prices, i + 1, memo, true) 
            );
        } else {
            profit = Math.Max(
                -prices[i] + DP(prices, i + 1, memo, true),
                DP(prices, i + 1, memo, false) 
            );
        }

        memo[(i, holding)] = profit;
        return profit;
    }
}
