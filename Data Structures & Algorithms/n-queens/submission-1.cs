public class Solution {
    public List<List<string>> SolveNQueens(int n) {
        HashSet<int> diag1 = new();
        HashSet<int> diag2 = new();
        HashSet<int> cols = new();
        List<List<string>> result = new();

        char[][] board = new char[n][];
        for (int i = 0; i < n; i++) {
            board[i] = new string('.', n).ToCharArray();
        }

        BackTrack(n, 0, board, result, diag1, diag2, cols);

        return result;
    }

    private void BackTrack(int n, int row, char[][] board, List<List<string>> result, HashSet<int> diag1, HashSet<int> diag2, HashSet<int> cols) {
        if (row == n) {
            var copy = new List<string>();
            foreach (var r in board) {
                copy.Add(new string(r));
            }
            result.Add(copy);
            return;
        }

        for (int c = 0; c < n; c++) {
            if (cols.Contains(c) || diag1.Contains(row - c) || diag2.Contains(row + c)) continue;
            cols.Add(c);
            diag1.Add(row - c);
            diag2.Add(row + c);
            board[row][c] = 'Q';
            BackTrack(n, row + 1, board, result, diag1, diag2, cols);
            board[row][c] = '.';
            diag1.Remove(row - c);
            diag2.Remove(row + c);
            cols.Remove(c);
        }
    }
}
