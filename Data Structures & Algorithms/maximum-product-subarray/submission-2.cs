public class Solution {
    public int MaxProduct(int[] nums) {
        int res = nums[0];
        int currMin = 1;
        int currMax = 1;

        foreach (int num in nums) {
            int tmp = currMax * num;
            currMax = Math.Max(Math.Max(num * currMax, num * currMin), num);
            currMin = Math.Min(Math.Min(tmp, num * currMin), num);
            res = Math.Max(res, currMax);
        }

        return res;
    }
}
