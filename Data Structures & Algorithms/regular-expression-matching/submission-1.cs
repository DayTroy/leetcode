public class Solution {
    public bool IsMatch(string s, string p) {
        Dictionary<(int, int), bool> memo = new();
        return DP(s, p, 0, 0, memo);
    }

    private bool DP(string s, string p, int i, int j, Dictionary<(int, int), bool> memo) {
        if (j >= p.Length) return i >= s.Length;

        if (memo.ContainsKey((i, j))) return memo[(i, j)];

        bool firstMatch = (i < s.Length && (p[j] == s[i] || p[j] == '.'));
        bool res;

        if (j + 1 < p.Length && p[j + 1] == '*') {
            res = DP(s, p, i, j + 2, memo) || (firstMatch && DP(s, p, i + 1, j, memo));
        } else {
            res = firstMatch && DP(s, p, i + 1, j + 1, memo);
        }

        memo[(i, j)] = res;
        return res;
    }
}
