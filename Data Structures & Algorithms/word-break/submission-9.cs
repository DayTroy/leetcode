public class Solution {
    public bool WordBreak(string s, List<string> wordDict) {
        int n = s.Length;
        bool[] dp = new bool[n + 1];
        Array.Fill(dp, false);
        dp[n] = true;

        for (int i = n - 1; i >= 0; i--) {
            foreach (string word in wordDict) {
                if (
                    i + word.Length <= n &&
                    s.AsSpan(i).StartsWith(word) &&
                    dp[i + word.Length] == true
                ) {
                    dp[i] = true;
                    break;
                }
            }
        }

        return dp[0];
    }
}
