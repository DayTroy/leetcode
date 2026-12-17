public class Solution {
    public int LengthOfLongestSubstring(string s) {
        int longest = 0;

        HashSet<char> window = new();

        int l = 0;
        for (int r = l; r < s.Length; r++) {
            while (window.Contains(s[r])) {
                window.Remove(s[l]);
                l++;
            }
            window.Add(s[r]);
            longest = Math.Max(longest, window.Count);
        }


        return longest;
    }
}