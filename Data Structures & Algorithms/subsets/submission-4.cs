public class Solution {
    List<List<int>> result = new();
    public List<List<int>> Subsets(int[] nums) {
        BackTrack(nums, new List<int>(), 0);
        return result;
    }

    public void BackTrack(int[] nums, List<int> path, int i) {
        result.Add(new List<int>(path));
        if (i == nums.Length) {
            return;
        }
    
        for (int j = i; j < nums.Length; j++) {
            path.Add(nums[j]);
            BackTrack(nums, path, j + 1);
            path.RemoveAt(path.Count - 1);
        }
    }
}