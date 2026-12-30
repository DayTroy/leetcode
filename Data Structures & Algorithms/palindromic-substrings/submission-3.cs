public class Solution {
    public int CountSubstrings(string s) {
        int n = s.Length;
        int count = 0;

        for (int i = 0; i < s.Length; i++) {
            Solve(s, i, i, ref count);
            Solve(s, i, i + 1, ref count);
        }

        return count;
    }

    public void Solve(string s, int l, int r, ref int count) {
        while (l >= 0 && r < s.Length && s[l] == s[r]) {
            count++;
            l--;
            r++;
        }
    }
}