public class Solution {
    public int MaxCoins(int[] nums) {
        List<int> balloons = new();

        balloons.Add(1);
        foreach (int num in nums) {
            balloons.Add(num);
        }
        balloons.Add(1);
        return DP(balloons.ToArray(), 0, balloons.Count - 1, new Dictionary<(int, int), int>());
    }

    public int DP(int[] arr, int left, int right, Dictionary<(int, int), int> memo) {
        if (left + 1 == right) return 0;
        if (memo.ContainsKey((left, right))) return memo[(left, right)];

        int res = 0;

        for (int i = left + 1; i <= right - 1; i++) {
            int coins = DP(arr, left, i, memo) + arr[left] * arr[i] * arr[right] + DP(arr, i, right, memo);
            res = Math.Max(res, coins);
        }
        memo[(left, right)] = res;

        return res;
    }
}
