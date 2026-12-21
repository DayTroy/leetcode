public class Solution {
    List<List<int>> result = new();
    public List<List<int>> Permute(int[] nums) {
        bool[] used = new bool[nums.Length];
        BackTrack(nums, used, new List<int>());
        return result;
    }

    public void BackTrack(int[] nums, bool[] used, List<int> path) {
        if (path.Count == nums.Length) {
            result.Add(new List<int>(path));
            return;
        }
        
        for (int i = 0; i < nums.Length; i++) {
            if (used[i]) continue;
            path.Add(nums[i]);
            used[i] = true;
            BackTrack(nums, used, path);
            path.RemoveAt(path.Count - 1);
            used[i] = false;
        }
    }
}
