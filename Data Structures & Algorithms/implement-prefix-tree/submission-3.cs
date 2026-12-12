public class TrieNode {
    public Dictionary<char, TrieNode> Children = new();
    public bool IsEndOfWord = false;
}

public class PrefixTree {
    private TrieNode root;
    public PrefixTree() {
        root = new();
    }
    
    public void Insert(string word) {
        TrieNode curr = root;
        foreach (char c in word) {
            if (!curr.Children.ContainsKey(c)) {
                curr.Children[c] = new TrieNode();
            }
            curr = curr.Children[c];
        }
        curr.IsEndOfWord = true;
    }
    
    public bool Search(string word) {
        TrieNode curr = root;
        foreach (char c in word) {
            if (curr.Children.ContainsKey(c)) {
                curr = curr.Children[c];
            } else return false;
        }
        return curr.IsEndOfWord;
    }
    
    public bool StartsWith(string prefix) {
        TrieNode curr = root;
        foreach (char c in prefix) {
            if (curr.Children.ContainsKey(c)) {
                curr = curr.Children[c];
            } else return false;
        }
        return true;
    }
}
