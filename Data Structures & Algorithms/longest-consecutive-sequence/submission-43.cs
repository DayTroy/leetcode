public class Solution {
    public int LongestConsecutive(int[] nums) {
        HashSet<int> numSet = new(nums);
        int res = 0;

        foreach (int num in numSet) {
            int length = 1;
            if (numSet.Contains(num - 1)) continue;

            while (numSet.Contains(num + length)) {
                length++;
            }
            res = Math.Max(res, length);

        }

        return res;
    }
}
