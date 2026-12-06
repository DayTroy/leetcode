public class Solution {
    public int LongestIncreasingPath(int[][] matrix) {
        int res = 1;
        Dictionary<(int, int), int> memo = new();
        for (int i = 0; i < matrix.Length; i++) {
            for (int j = 0; j < matrix[0].Length; j++) {
                res = Math.Max(res, DP(matrix, i, j, -1, memo));
            }
        }
        return res;
    }

    public int DP(int[][] matrix, int row, int col, int currItem, Dictionary<(int, int), int> memo) {
        if (row == matrix.Length || col == matrix[0].Length || row < 0 || col < 0) return 0;
        if (currItem >= matrix[row][col]) return 0;

        if (memo.ContainsKey((row, col))) return memo[(row, col)];
        int res = 0;

        for (int i = row; i < matrix.Length; i++) {
            for (int j = col; j < matrix[0].Length; j++) {
                int x1 = 1 + DP(matrix, row + 1, col, matrix[row][col], memo);
                int x2 = 1 + DP(matrix, row, col + 1, matrix[row][col], memo);
                int x3 = 1 + DP(matrix, row - 1, col, matrix[row][col], memo);
                int x4 = 1 + DP(matrix, row, col - 1, matrix[row][col], memo);
                res = new[] { x1, x2, x3, x4 }.Max();
            }
        }

        memo[(row, col)] = res;

        return res;
    }
}
