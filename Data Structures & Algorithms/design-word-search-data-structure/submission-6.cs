public class TrieNode {
    public Dictionary<char, TrieNode> Children = new();
    public bool IsEndOfWord = false;
}

public class WordDictionary {
    TrieNode root;
    public WordDictionary() {
        root = new();
    }
    
    public void AddWord(string word) {
        TrieNode curr = root;
        int i = 0;
        while (curr != null && i < word.Length) {
            if (!curr.Children.ContainsKey(word[i])) {
                curr.Children[word[i]] = new TrieNode();
            }
            curr = curr.Children[word[i]];
            i++;
        }
        curr.IsEndOfWord = true;
    }

    public bool Search(string word) {
        TrieNode curr = root;
        return DFS(word, 0, curr);
    }

    public bool DFS(string word, int i, TrieNode curr) {
        if (i == word.Length) {
            if (curr.IsEndOfWord) {
                return true;
            } else {
                return false;
            }
        }

        if (word[i] == '.') {
            foreach (TrieNode neighbor in curr.Children.Values) {
                if (DFS(word, i + 1, neighbor)) return true;
            }
        }

        if (!curr.Children.ContainsKey(word[i])) return false;
        
        curr = curr.Children[word[i]];

        return DFS(word, i + 1, curr);
    }
}