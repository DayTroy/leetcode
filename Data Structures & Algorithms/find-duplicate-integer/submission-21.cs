public class Solution {
    public int FindDuplicate(int[] nums) {
        int s = 0;
        int f = 0;

        while (true) {
            s = nums[s];
            f = nums[nums[f]];

            if (s == f) break;
        }

        int c = 0;
        while (nums[c] != nums[s]) {
            c = nums[c];
            s = nums[s];
        }
        return nums[c];
    }
}
