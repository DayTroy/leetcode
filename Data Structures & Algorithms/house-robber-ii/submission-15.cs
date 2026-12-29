public class Solution {
    public int Rob(int[] nums) {
        int n = nums.Length;
        if (n == 1) return nums[0];
        return Math.Max(DP(nums[..(n - 1)], 0, new Dictionary<int, int>()), DP(nums[1..n], 0, new Dictionary<int, int>()));
    }

    public int DP(int[] nums, int i, Dictionary<int, int> memo) {
        if (i >= nums.Length) return 0;

        if (memo.ContainsKey(i)) return memo[i];

        int res = Math.Max(nums[i] + DP(nums, i + 2, memo), DP(nums, i + 1, memo));

        memo[i] = res;

        return res;
    }
}
