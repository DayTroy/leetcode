public class Solution {
    public int[] DailyTemperatures(int[] temperatures) {
        int n = temperatures.Length;
        int[] result = new int[n];
        Stack<(int Temp, int Ind)> stack = new();

        for (int i = 0; i < n; i++) {
            while (stack.TryPeek(out var top) && top.Temp < temperatures[i]) {
                var (_, stackInd) = stack.Pop();
                result[stackInd] = i - stackInd;
            }

            stack.Push((temperatures[i], i));
        }

        return result;
    }
}
