public class Solution {
    public int CarFleet(int target, int[] position, int[] speed) {
        Stack<double> fleets = new();
        
        int[][] cars = position
            .Select((x, i) => new int[2] { x, speed[i] })
            .OrderByDescending(x => x[0])
            .ToArray();

        for (int i = 0; i < cars.Length; i++) {
            double time = (double)(target - cars[i][0]) / cars[i][1];

            if (fleets.Count == 0 || fleets.Peek() < time) {
                fleets.Push(time);
            }
        }

        return fleets.Count;
    }
}
