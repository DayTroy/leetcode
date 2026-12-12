public class TrieNode {
    public Dictionary<char, TrieNode> Children = new();
    public bool isEndOfWord = false;
}

public class WordDictionary {
    TrieNode root;
    public WordDictionary() {
        root = new();
    }
    
    public void AddWord(string word) {
        TrieNode curr = root;

        foreach (char c in word) {
            if (!curr.Children.ContainsKey(c)) {
                curr.Children[c] = new TrieNode();
            }
            curr = curr.Children[c];
        }
        curr.isEndOfWord = true;
    }
    
    public bool Search(string word) {
        return DFS(word, 0, root);
    }

    private bool DFS(string word, int index, TrieNode node) {
        if (index == word.Length) return node.isEndOfWord;

        char c = word[index];
        if (c == '.') {
            foreach (TrieNode child in node.Children.Values) {
                if (DFS(word, index + 1, child)) return true;
            }
            return false;
        } else {
            if (!node.Children.ContainsKey(c)) return false;
            return DFS(word, index + 1, node.Children[c]);
        }
    }

}
