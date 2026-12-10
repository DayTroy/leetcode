public class Solution {
    public List<string> LetterCombinations(string digits) {
        List<string> res = new();
        if (digits == "") return res;
        Dictionary<char, string> phoneMapper = new() 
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
        
        List<string> letters = digits
            .Select(x => phoneMapper.GetValueOrDefault(x, ""))
            .ToList();

        
        BackTrack(letters, new List<char>(), 0, res);
        return res;
    }

    public void BackTrack(List<string> letters, List<char> path, int i, List<string> res) {
        if (path.Count == letters.Count) {
            res.Add(string.Join("", path));
            return;
        }

        for (int j = 0; j < letters[i].Length; j++) {
            path.Add(letters[i][j]);
            BackTrack(letters, path, i + 1, res);
            path.RemoveAt(path.Count - 1);
        }
    }
}
