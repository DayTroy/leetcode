public class Solution {
    public List<List<string>> SolveNQueens(int n) {
        HashSet<int> diag1 = new();
        HashSet<int> diag2 = new();
        HashSet<int> cols = new();

        List<List<string>> result = new();

        BackTrack(n, 0, new List<string>(), result, diag1, diag2, cols);

        return result;
    }

    private void BackTrack(int n, int row, List<string> path, List<List<string>> result, HashSet<int> diag1, HashSet<int> diag2, HashSet<int> cols) {
        if (path.Count == n) {
            result.Add(new List<string>(path));
            return;
        }

        char[] rowChars = new char[n];
        Array.Fill(rowChars, '.');

        for (int c = 0; c < n; c++) {
            if (cols.Contains(c) || diag1.Contains(row - c) || diag2.Contains(row + c)) continue;
            cols.Add(c);
            diag1.Add(row - c);
            diag2.Add(row + c);
            rowChars[c] = 'Q';
            path.Add(new string(rowChars));
            BackTrack(n, row + 1, path, result, diag1, diag2, cols);
            path.RemoveAt(path.Count - 1);
            rowChars[c] = '.';
            diag1.Remove(row - c);
            diag2.Remove(row + c);
            cols.Remove(c);
        }
    }
}
