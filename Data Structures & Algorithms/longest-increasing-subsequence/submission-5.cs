public class Solution {
    public int LengthOfLIS(int[] nums) {
        int n = nums.Length;
        int[] dp = new int[n + 1];
        Array.Fill(dp, 1);

        dp[n] = 0;

        for (int i = n - 1; i >= 0; i--) {
            for (int j = i; j < nums.Length; j++) {
                if (nums[i] < nums[j]) {
                    dp[i] = Math.Max(dp[i], 1 + dp[j]);
                }
            }
        }

        return dp.Max();
    }
}
