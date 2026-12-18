public class Solution {
    public int FindMin(int[] nums) {
        int l = 0;
        int r = nums.Length - 1;
        int minVal = int.MaxValue;

        while (l <= r) {
            int m = (l + r) / 2;
            minVal = Math.Min(minVal, nums[m]);

            if (nums[m] > nums[r]) {
                l = m + 1;
            } else {
                r = m - 1; 
            }
        }

        return minVal;
    }
}
