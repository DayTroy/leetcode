public class Solution {
    public int LongestCommonSubsequence(string text1, string text2) {
        Dictionary<(int, int), int> memo = new();
        return DP(text1, text2, 0, 0, memo);
    }

    public int DP(string text1, string text2, int i, int j, Dictionary<(int, int), int> memo) {
        if (i >= text1.Length || j >= text2.Length) return 0;
        if (memo.ContainsKey((i, j))) return memo[(i, j)];

        int res;
        if (text1[i] == text2[j]) {
            res = 1 + DP(text1, text2, i + 1, j + 1, memo);
        } else {
            res = Math.Max(DP(text1, text2, i + 1, j, memo), DP(text1, text2, i, j + 1, memo));
        }

        memo[(i, j)] = res;
        return res;
    }
}
