public class Solution {
    public bool SearchMatrix(int[][] matrix, int target) {
        int l = 0;
        int cols = matrix[0].Length;
        int rows = matrix.Length;
        int r = cols * rows - 1;

        while (l <= r) {
            int m = (l + r) / 2;
            int midValue = matrix[m / cols][m % cols];

            if (target < midValue) {
                r = m - 1;
            } else if (target > midValue) {
                l = m + 1;
            } else {
                return true;
            }
        }

        return false;
    }
}
