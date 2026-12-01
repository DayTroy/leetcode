public class Solution {
    public bool CanPartition(int[] nums) {
        int totalSum = nums.Sum();
        if (totalSum % 2 != 0) return false;
        int target = totalSum / 2;
        for (int i = 0; i < nums.Length; i++) {
            if (DP(nums, i, target, 0)) return true;
        }

        return false;
    }

    public bool DP(int[] nums, int i, int target, int acc) {
        if (acc == target) return true;
        if (acc > target) return false;

        for (int j = i; j < nums.Length; j++) {
            if (DP(nums, j + 1, target, acc + nums[j])) return true;
        }

        return false;
    }
}
