public class Solution {
    public int MinEatingSpeed(int[] piles, int h) {
        int l = 1;
        int r = piles.Max();
        int minSpeed = r;

        while (l <= r) {
            int m = (l + r) / 2;
            long totalHours = 0;

            foreach (int pile in piles) {
                totalHours += (pile + m - 1) / m;
            }

            if (totalHours <= h) {
                minSpeed = m;
                r = m - 1;
            } else {
                l = m + 1;
            }
        }

        return minSpeed;
    }
}
