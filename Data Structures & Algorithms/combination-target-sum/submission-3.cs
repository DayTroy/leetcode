public class Solution {
    public List<List<int>> CombinationSum(int[] nums, int target) {
        List<List<int>> combinations = new();
        BackTrack(nums, target, 0, new List<int>(), combinations);
        return combinations;
    }

    public void BackTrack(int[] nums, int remaining, int startIndex, List<int> path, List<List<int>> res) {
        if (remaining < 0) return;

        if (remaining == 0) {
            res.Add(new List<int>(path));
            return;
        }
        
        for (int i = startIndex; i < nums.Length; i++) {
            path.Add(nums[i]);
            BackTrack(nums, remaining - nums[i], i, path, res);
            path.RemoveAt(path.Count - 1);
        }
    }
}