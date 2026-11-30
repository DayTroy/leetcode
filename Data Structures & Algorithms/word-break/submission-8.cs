public class Solution {
    public bool WordBreak(string s, List<string> wordDict) {
        return DP(s, wordDict, 0, new Dictionary<int, bool>());
    }

    public bool DP(string s, List<string> wordDict, int start, Dictionary<int, bool> memo) {
        if (memo.ContainsKey(start)) return memo[start];
        if (start == s.Length) return true;

        foreach (string word in wordDict) {
            if (s.AsSpan(start).StartsWith(word)) {
                if (DP(s, wordDict, start + word.Length, memo)) {
                    memo[start] = true;
                    return true;
                };
            }
        }

        memo[start] = false;

        return false;
    }
}
