public class Solution {
    public int CanCompleteCircuit(int[] gas, int[] cost) {
        if (gas.Sum() < cost.Sum()) return -1;

        int startIndex = 0;
        int i = 0;
        int tank = 0;

        while (i < gas.Length) {
            tank += gas[i] - cost[i];
            if (tank < 0) {
                tank = 0;
                startIndex = i + 1;
            }
            i++;
        }
        return startIndex;
    }
}
