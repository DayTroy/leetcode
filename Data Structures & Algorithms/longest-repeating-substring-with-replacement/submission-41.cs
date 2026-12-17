public class Solution {
    public int CharacterReplacement(string s, int k) {
        int longest = 0;
        Dictionary<char, int> frequency = new();
        int maxF = 0;
        int l = 0;

        for (int r = l; r < s.Length; r++) {
            if (!frequency.ContainsKey(s[r])) {
                frequency[s[r]] = 0;
            }
            frequency[s[r]]++;

            maxF = Math.Max(maxF, frequency[s[r]]);

            while (r - l + 1 - maxF > k) {
                frequency[s[l]]--;
                l++;
            }

            longest = Math.Max(longest, r - l + 1);
        }


        return longest;
    }
}
