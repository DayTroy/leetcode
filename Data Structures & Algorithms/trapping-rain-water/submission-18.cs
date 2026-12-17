public class Solution {
    public int Trap(int[] height) {
        int l = 0;
        int r = height.Length - 1;
        int lMax = height[l];
        int rMax = height[r];
        int res = 0;

        while (l < r) {
            lMax = Math.Max(lMax, height[l]);
            rMax = Math.Max(rMax, height[r]);

            if (lMax < rMax) {
                res += lMax - height[l];
                l++;
            } else {
                res += rMax - height[r];
                r--;
            }

        }

        return res;
    }
}
