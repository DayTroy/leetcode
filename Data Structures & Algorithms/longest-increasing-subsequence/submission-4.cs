public class Solution {
    public int LengthOfLIS(int[] nums) {
        int res = 0;
        Dictionary<int, int> memo = new();
        for (int i = 0; i < nums.Length; i++) {
            res = Math.Max(res, DP(nums, i, memo));
        }
        return res;
    }

    public int DP(int[] nums, int i, Dictionary<int, int> memo, int max = 1) {
        if (i == nums.Length) return 0;
        if (memo.ContainsKey(i)) return memo[i];

        for (int j = i; j < nums.Length; j++) {
            if (nums[i] < nums[j]) {
                max = Math.Max(max, 1 + DP(nums, j, memo));
            }
        }
        memo[i] = max;
        return max;
    }
}
