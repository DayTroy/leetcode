public class Solution {
    public string LongestPalindrome(string s) {
        int n = s.Length;
        int start = 0;
        int end = 0;

        for (int i = 0; i < s.Length; i++) {
            Solve(s, i, i, ref start, ref end);
            Solve(s, i, i + 1, ref start, ref end);
        }

        return s[start..(end + 1)];
    }

    public void Solve(string s, int l, int r, ref int start, ref int end) {
        while (l >= 0 && r < s.Length && s[l] == s[r]) {
            if (r - l > end - start) {
                start = l;
                end = r;
            }
            l--;
            r++;
        }
    }
}
