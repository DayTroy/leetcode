public class Solution {
    public string Encode(IList<string> strs) {
        StringBuilder res = new();

        foreach (string str in strs) {
            res.Append(str.Length);
            res.Append("#");
            res.Append(str);
        }

        return res.ToString();
    }

    public List<string> Decode(string s) {
        int i = 0;
        List<string> res = new();

        while (i < s.Length) {
            int j = i;
            while (s[j] != '#') {
                j++;
            }

            int size = int.Parse(s[i..j]);

            i = j + 1;
            res.Add(s.Substring(i, size));
            i += size;
        }

        return res;
    }
}
