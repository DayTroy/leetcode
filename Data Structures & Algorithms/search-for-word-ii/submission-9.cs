public class TrieNode {
    public Dictionary<char, TrieNode> Children = new();
    public bool IsEnd = false;
}

public class Solution {
    public List<string> FindWords(char[][] board, string[] words) {
        List<string> result = new();
        TrieNode root = new();

        foreach (string word in words) {
            InsertWord(root, word);
        }

        for (int i = 0; i < board.Length; i++) {
            for (int j = 0; j < board[i].Length; j++) {
                DFS(board, i, j, root, new HashSet<(int, int)>(), new StringBuilder(), result);
            }
        }

        return result;
    }


    private void InsertWord(TrieNode node, string word) {
        TrieNode curr = node;

        foreach (char c in word) {
            if (!curr.Children.ContainsKey(c)) {
                curr.Children[c] = new TrieNode();
            }
            curr = curr.Children[c];
        }
        curr.IsEnd = true;
    }

    public void DFS(char[][] board, int row, int col, TrieNode node, HashSet<(int, int)> visited, StringBuilder path, List<string> result) {
        if (
            row < 0 || row == board.Length || 
            col < 0 || col == board[0].Length || 
            visited.Contains((row, col)) || 
            !node.Children.ContainsKey(board[row][col])) {
            return;
        }

        TrieNode nextNode = node.Children[board[row][col]];
        visited.Add((row, col));
        path.Append(board[row][col]);

        if (nextNode.IsEnd) {
            result.Add(path.ToString());
            nextNode.IsEnd = false;
        }

        DFS(board, row + 1, col, nextNode, visited, path, result);
        DFS(board, row - 1, col, nextNode, visited, path, result);
        DFS(board, row, col + 1, nextNode, visited, path, result);
        DFS(board, row, col - 1, nextNode, visited, path, result);

        path.Length--;
        visited.Remove((row, col));
    }
}
