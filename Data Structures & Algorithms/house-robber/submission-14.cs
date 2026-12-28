public class Solution {
    public int Rob(int[] nums) {
        Dictionary<int, int> memo = new();
        return Math.Max(DP(nums, 0, memo), DP(nums, 1, memo));
    }

    public int DP(int[] nums, int i, Dictionary<int, int> memo) {
        if (i >= nums.Length) return 0;
        if (memo.ContainsKey(i)) return memo[i];

        int res = 0;

        res += Math.Max(DP(nums, i + 1, memo), nums[i] + DP(nums, i + 2, memo));

        memo[i] = res;

        return res;
    }
}
