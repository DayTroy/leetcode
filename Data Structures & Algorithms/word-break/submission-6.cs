public class Solution {
    public bool WordBreak(string s, List<string> wordDict) {
        if(DP(s, wordDict, 0, new Dictionary<int, bool>())) return true;
        return false;
    }

    public bool DP(string s, List<string> wordDict, int start, Dictionary<int, bool> memo) {
        if (start == s.Length) return true;
        if (start > s.Length) return false;

        if (memo.ContainsKey(start)) return memo[start];
        
        foreach (string wordItem in wordDict) {
            if (s.AsSpan(start).StartsWith(wordItem)) {
                if (DP(s, wordDict, start + wordItem.Length, memo)) {
                    memo[start] = true;
                    return true;
                }
            }
        }
        memo[start] = false;
        return false;
    }
}
