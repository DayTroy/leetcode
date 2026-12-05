public class Solution {
    public int FindTargetSumWays(int[] nums, int target) {
        Dictionary<(int, int), int> memo = new();
        return DP(nums, target, 0, memo);
    }

    public int DP(int[] nums, int remaining, int i, Dictionary<(int, int), int> memo) {
        if (remaining == 0 && i == nums.Length) return 1;
        if (i >= nums.Length) return 0;

        if (memo.ContainsKey((i, remaining))) return memo[(i, remaining)];

        int res = 0;
        res += DP(nums, remaining - nums[i], i + 1, memo);
        res += DP(nums, remaining + nums[i], i + 1, memo);

        memo[(i, remaining)] = res;

        return res;
    }
}
