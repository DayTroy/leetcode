public class Solution {
    public bool CheckInclusion(string s1, string s2) {
        Dictionary<char, int> s1Freq = new();

        foreach (char ch1 in s1) {
            if (!s1Freq.ContainsKey(ch1)) {
                s1Freq[ch1] = 0;
            }
            s1Freq[ch1]++;
        }

        int need = s1Freq.Count;


        for (int i = 0; i < s2.Length; i++) {
            int count = 0;
            Dictionary<char, int> s2Freq = new();
            for (int j = i; j < s2.Length; j++) {
                if (!s2Freq.ContainsKey(s2[j])) {
                    s2Freq[s2[j]] = 0;
                }
                s2Freq[s2[j]]++;
                if (!s1Freq.ContainsKey(s2[j])) break;

                foreach (var (key, value) in s1Freq) {
                    if (s2Freq.ContainsKey(key) && s2Freq[key] == s1Freq[key]) {
                        count++;
                    } else {
                        count = 0;
                        break;
                    }
                }

                if (count == need) {
                    return true;
                }
            }
        }

        return false;
    }
}
