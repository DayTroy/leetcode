public class Solution {
    public bool IsInterleave(string s1, string s2, string s3) {
        if (s1.Length + s2.Length != s3.Length) return false;

        Dictionary<(int, int), bool> memo = new();

        return DP(s1, s2, s3, 0, 0, memo);
    }

    public bool DP(string s1, string s2, string s3, int i, int j, Dictionary<(int, int), bool> memo) {
        if (i == s1.Length && j == s2.Length) return true;
        if (memo.ContainsKey((i, j))) return memo[(i, j)];

        bool res = false;
        int k = i + j;
        if (i < s1.Length && s1[i] == s3[k]) {
            if(DP(s1, s2, s3, i + 1, j, memo)) res = true;
        }

        if (j < s2.Length && s2[j] == s3[k]) {
            if(DP(s1, s2, s3, i, j + 1, memo)) res = true;
        }

        memo[(i, j)] = res;
        return res;
    }
}
