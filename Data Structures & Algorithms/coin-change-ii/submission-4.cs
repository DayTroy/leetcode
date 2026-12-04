public class Solution {
    public int Change(int amount, int[] coins) {
        int n = coins.Length;
        int[,] dp = new int[n + 1, amount + 1];

        for (int i = 0; i <= n; i++) {
            dp[i, 0] = 1;
        }

        for (int i = n - 1; i >= 0; i--) {
            for (int rem = 1; rem <= amount; rem++) {
                int skip = dp[i + 1, rem];
                int take = (rem >= coins[i]) ? dp[i, rem - coins[i]] : 0;
                
                dp[i, rem] = skip + take;
            }
        }

        return dp[0, amount];
    }
}
