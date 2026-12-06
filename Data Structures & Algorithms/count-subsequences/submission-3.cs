public class Solution {
    public int NumDistinct(string s, string t) {
        Dictionary<(int, int), int> memo = new();
        return DP(s, t, 0, 0, memo);
    }

    private int DP(string s, string t, int i, int j, Dictionary<(int, int), int> memo) {
        if (j == t.Length) return 1;
        if (i == s.Length) return 0;

        if (memo.ContainsKey((i, j))) return memo[(i, j)];

        int res = 0;

        res += DP(s, t, i + 1, j, memo);
        if (s[i] == t[j]) {
            res += DP(s, t, i + 1, j + 1, memo);
        }

        memo[(i, j)] = res;
        return res;
    }
}
