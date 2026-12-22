public class Solution {
    public bool Exist(char[][] board, string word) {
        for (int i = 0; i < board.Length; i++) {
            for (int j = 0; j < board[i].Length; j++) {
                if (DFS(board, new HashSet<(int, int)>(), i, j, word, 0)) return true;
            }
        }

        return false;
    }

    public bool DFS(char[][] board, HashSet<(int, int)> visited, int row, int col, string word, int i) {
        if (i == word.Length) return true;
        if (
            row == board.Length || 
            row < 0 || 
            col == board[0].Length || 
            col < 0 || 
            visited.Contains((row, col))
        ) return false;
        if (word[i] != board[row][col]) return false;

        visited.Add((row, col));

        bool result = DFS(board, visited, row + 1, col, word, i + 1) || 
            DFS(board, visited, row - 1, col, word, i + 1) ||
            DFS(board, visited, row, col + 1, word, i + 1) ||
            DFS(board, visited, row, col - 1, word, i + 1);
        
        visited.Remove((row, col));

        return result;
    }
}
