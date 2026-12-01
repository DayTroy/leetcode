public class Solution {
    public bool CanPartition(int[] nums) {
        int totalSum = nums.Sum();
        if (totalSum % 2 != 0) return false;
        int target = totalSum / 2;
        Dictionary<(int, int), bool> memo = new();
        if (DP(nums, 0, target, 0, memo)) return true;
        return false;
    }

    public bool DP(int[] nums, int i, int target, int acc, Dictionary<(int, int), bool> memo) {
        if (acc == target) return true;
        if (acc > target) return false;
        if (memo.ContainsKey((acc, i))) return memo[(acc, i)];

        for (int j = i; j < nums.Length; j++) {
            if (DP(nums, j + 1, target, acc + nums[j], memo)) {
                memo[(acc, j)] = true;
                return true;
            };
        }

        memo[(acc, i)] = false;
        return false;
    }
}
