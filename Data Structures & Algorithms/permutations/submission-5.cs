public class Solution {
    List<List<int>> result = new();
    public List<List<int>> Permute(int[] nums) {
        BackTrack(nums, 0, new List<int>());
        return result;
    }

    public void BackTrack(int[] nums, int startIndex, List<int> path) {
        if (path.Count == nums.Length) {
            result.Add(new List<int>(path));
            return;
        }
        
        for (int i = 0; i < nums.Length; i++) {
            if (path.Contains(nums[i])) continue;
            path.Add(nums[i]);
            BackTrack(nums, i + 1, path);
            path.RemoveAt(path.Count - 1);
        }
    }
}
