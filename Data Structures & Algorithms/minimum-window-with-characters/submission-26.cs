public class Solution {
    public string MinWindow(string s, string t) {
        int resLen = int.MaxValue;
        int[] resIndices = new int[2];

        Dictionary<char, int> tDict = new();
        
        foreach (char ch in t) {
            if (!tDict.ContainsKey(ch)) {
                tDict[ch] = 0;
            }
            tDict[ch]++;
        }

        int need = tDict.Count;
        Dictionary<char, int> sDict = new();
        int count = 0;
        int l = 0;

        for (int r = l; r < s.Length; r++) {
            if (!sDict.ContainsKey(s[r])) {
                sDict[s[r]] = 0;
            }
            sDict[s[r]]++;

            if (tDict.ContainsKey(s[r]) && tDict[s[r]] == sDict[s[r]]) {
                count++;
            }

            while (count == need) {
                if (r - l + 1 < resLen) {
                    resLen = r - l + 1;
                    resIndices[0] = l;
                    resIndices[1] = r;
                }

                sDict[s[l]]--;

                if (tDict.ContainsKey(s[l]) && sDict[s[l]] < tDict[s[l]]) {
                    count--;
                }

                l++;
            }
        }


        return resLen == int.MaxValue ? "" : s[resIndices[0]..(resIndices[1] + 1)];
    }
}