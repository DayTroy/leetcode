public class Solution {
    public int ClimbStairs(int n) {
        Dictionary<int, int> memo = new();
        return DP(n, 0, memo);
    }

    public int DP(int n, int i, Dictionary<int, int> memo) {
        if (i == n) return 1;
        if (i > n) return 0;
        if (memo.ContainsKey(i)) return memo[i];

        int result = DP(n, i + 1, memo) + DP(n, i + 2, memo);

        memo[i] = result;

        return result;
    }
}
