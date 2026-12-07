public class Solution {
    public int MinDistance(string word1, string word2) {
        Dictionary<(int, int), int> memo = new();
        return DP(word1, word2, 0, 0, memo);
    }

    public int DP(string word1, string word2, int i, int j, Dictionary<(int, int), int> memo) {
        if (memo.ContainsKey((i, j))) return memo[(i, j)];
        if (j == word2.Length) {
            return word1.Length - i;
        }

        if (i == word1.Length) {
            return word2.Length - j;
        }

        int res = 0;
        if (word1[i] == word2[j]) {
            res += DP(word1, word2, i + 1, j + 1, memo);
        } else {
            int x = 1 + DP(word1, word2, i + 1, j, memo);
            int y = 1 + DP(word1, word2, i, j + 1, memo);
            int z = 1 + DP(word1, word2, i + 1, j + 1, memo);
            res += Math.Min(Math.Min(x, y), z);
        }

        memo[(i, j)] = res;

        return res;
    }
}
