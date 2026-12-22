public class Solution {
    List<List<string>> res = new();
    public List<List<string>> Partition(string s) {
        BackTrack(s, new List<string>(), 0);
        return res;
    }

    public void BackTrack(string s, List<string> path, int startIndex) {
        if (startIndex == s.Length) {
            res.Add(new List<string>(path));
            return;
        }

        for (int i = startIndex; i < s.Length; i++) {
            string substring = s.Substring(startIndex, i - startIndex + 1);
            
            if (IsPalindrome(substring)) {
                path.Add(substring);
                BackTrack(s, path, i + 1);
                path.RemoveAt(path.Count - 1);
            }
        }
     }

    public bool IsPalindrome(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return false;

        int left = 0;
        int right = text.Length - 1;

        while (left < right)
        {
            while (left < right && !char.IsLetterOrDigit(text[left]))
                left++;

            while (left < right && !char.IsLetterOrDigit(text[right]))
                right--;

            if (char.ToLowerInvariant(text[left]) != char.ToLowerInvariant(text[right]))
                return false;

            left++;
            right--;
        }

        return true;
    }
}
