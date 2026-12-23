public class Solution {
    public int Jump(int[] nums) {
        int l = 0;
        int r = 0;
        int res = 0;
        int reach = 0;

        while (r < nums.Length - 1) {
            for (int i = l; i <= r; i++) {
                reach = Math.Max(reach, nums[i] + i);
            }

            l = r + 1;
            r = reach;
            res++;
        }

        return res;
    }
}
