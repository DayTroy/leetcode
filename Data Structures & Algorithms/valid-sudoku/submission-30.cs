public class Solution {
    public bool IsValidSudoku(char[][] board) {
        List<HashSet<char>> rows = new();
        List<HashSet<char>> cols = new();
        List<HashSet<char>> boxs = new();

        for (int i = 0; i < 9; i++) {
            rows.Add(new HashSet<char>());
            cols.Add(new HashSet<char>());
            boxs.Add(new HashSet<char>());
        }

        for (int row = 0; row < 9; row++) {
            for (int col = 0; col < 9; col++) {
                char num = board[row][col];
                if (num == '.') continue;
                int boxRow = row / 3;
                int boxCol = col / 3;

                int k = 3 * boxRow + boxCol;
                if
                (
                    rows[row].Contains(num) ||
                    cols[col].Contains(num) ||
                    boxs[k].Contains(num)
                ) 
                {
                    return false;
                }
                

                rows[row].Add(num);
                cols[col].Add(num);
                boxs[k].Add(num);
            }
        }

        return true;
    }
}
