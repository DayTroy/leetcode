public class Solution {
    public int LengthOfLIS(int[] nums) {
        int max = 0;
        Dictionary<int, int> memo = new();
        for (int i = 0; i < nums.Length; i++) {
            max = Math.Max(max, DP(nums, i, 1, memo));
        }
        return max;
    }

    public int DP(int[] nums, int i, int max, Dictionary<int, int> memo) {
        if (i >= nums.Length) return 0;
        if (memo.ContainsKey(i)) return memo[i];

        for (int j = i + 1; j < nums.Length; j++) {
            if (nums[i] < nums[j]) {
                max = Math.Max(max, 1 + DP(nums, j, 1, memo));
            }
        }
        memo[i] = max;
        return max;
    }
}
