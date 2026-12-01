public class Solution {
    public int UniquePaths(int m, int n) {
        Dictionary<(int, int), int> memo = new();
        return DFS(0, 0, m, n, memo);
    }

    public int DFS(int row, int col, int m, int n, Dictionary<(int, int), int> memo) {
        if (row == m - 1 && col == n - 1) return 1;
        if (row >= m || col >= n || row < 0 || col < 0) return 0;

        if (memo.ContainsKey((row, col))) return memo[(row, col)];

        int res = DFS(row + 1, col, m, n, memo) + DFS(row, col + 1, m, n, memo);
        memo[(row, col)] = res;
        return res;
        // return DFS(row + 1, col, m, n, memo) + DFS(row, col + 1, m, n, memo);
    }
}

// + DFS(row - 1, col, m, n)
//             + DFS(row, col - 1, m, n);