public class TrieNode {
    public Dictionary<char, TrieNode> Children = new();
    public bool IsEnd = false;
}

public class PrefixTree {
    TrieNode root;

    public PrefixTree() {
        root = new();
    }
    
    public void Insert(string word) {
        TrieNode curr = root;

        int i = 0;
        while (curr != null && i < word.Length) {
            if (!curr.Children.ContainsKey(word[i])) {
                curr.Children[word[i]] = new TrieNode();
            }
            curr = curr.Children[word[i]];
            i++;
        }
        curr.IsEnd = true;
    }
    
    public bool Search(string word) {
        TrieNode curr = root;

        int i = 0;
        while (curr != null && i < word.Length) {
            if (!curr.Children.ContainsKey(word[i])) return false;
            curr = curr.Children[word[i]];
            i++;
        }
        return curr.IsEnd;
    }
    
    public bool StartsWith(string prefix) {
        TrieNode curr = root;
        int i = 0;
        while (curr != null && i < prefix.Length) {
            if (!curr.Children.ContainsKey(prefix[i])) return false;
            curr = curr.Children[prefix[i]];
            i++;
        }
        return true;
    }
}
