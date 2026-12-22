public class Solution {
    public List<string> res = new();
    public Dictionary<char, string> phoneMapper = new() 
    { 
        ['2'] = "abc", 
        ['3'] = "def", 
        ['4'] = "ghi", 
        ['5'] = "jkl", 
        ['6'] = "mno", 
        ['7'] = "pqrs", 
        ['8'] = "tuv", 
        ['9'] = "wxyz" 
    };

    public List<string> LetterCombinations(string digits) {
        if (digits == "") return res;
        
        BackTrack(digits, new StringBuilder(), 0);
        
        return res;
    }

    public void BackTrack(string digits, StringBuilder path, int startIndex) {
        if (path.Length == digits.Length) {
            res.Add(path.ToString());
            return;
        }

        for (int i = startIndex; i < digits.Length; i++) {
            string letters = phoneMapper[digits[i]];
            for (int j = 0; j < letters.Length; j++) {
                path.Append(letters[j]);
                BackTrack(digits, path, i + 1);
                path.Remove(path.Length - 1, 1);
            }
        }
    }
}
