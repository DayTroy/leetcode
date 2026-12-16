public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        Dictionary<string, List<string>> anagrams = new();

        foreach (string str in strs) {
            int[] count = new int[26];
            Array.Fill(count, 0);
            foreach (char ch in str) {
                count[ch - 'a'] += 1;
            }
            string key = string.Join("#", count);

            if (!anagrams.ContainsKey(key)) {
                anagrams[key] = new List<string>();
            }
            anagrams[key].Add(str);
        }

        return anagrams.Values.ToList();
    }
}