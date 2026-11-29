public class Solution {
    public int MaxProduct(int[] nums) {
        int res = nums[0];
        int currMin = 1;
        int currMax = 1;

        foreach (int num in nums) {
            int maxF = currMax * num;
            int minF = currMin * num;
            currMax = Math.Max(Math.Max(maxF, minF), num);
            currMin = Math.Min(Math.Min(maxF, minF), num);
            res = Math.Max(res, currMax);
        }

        return res;
    }
}
