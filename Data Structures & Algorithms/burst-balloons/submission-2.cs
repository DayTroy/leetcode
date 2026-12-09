public class Solution {
    public int MaxCoins(int[] nums) {
        List<int> balloons = new();

        balloons.Add(1);
        foreach (int num in nums) {
            balloons.Add(num);
        }
        balloons.Add(1);
        return DP(balloons.ToArray(), 1, balloons.Count - 2, new Dictionary<(int, int), int>());
    }

    public int DP(int[] arr, int left, int right, Dictionary<(int, int), int> memo) {
        if (left > right) return 0;
        if (memo.ContainsKey((left, right))) return memo[(left, right)];

        int res = 0;

        for (int i = left; i < right + 1; i++) {
            int coins = arr[left - 1] * arr[i] * arr[right + 1] + DP(arr, left, i - 1, memo) + DP(arr, i + 1, right, memo);
            res = Math.Max(res, coins);
        }
        memo[(left, right)] = res;

        return res;
    }
}
