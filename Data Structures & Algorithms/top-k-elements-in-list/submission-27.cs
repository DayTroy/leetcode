public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        List<List<int>> buckets = new();

        for (int i = 0; i <= nums.Length; i++) {
            buckets.Add(new List<int>());
        }

        Dictionary<int, int> frequency = new();

        foreach (int num in nums) {
            if (!frequency.ContainsKey(num)) {
                frequency[num] = 1;
            } else {
                frequency[num]++;
            }
        }

        foreach (var (key, value) in frequency) {
            buckets[value].Add(key);
        }

        List<int> result = new();

        for (int i = buckets.Count - 1; i >= 0; i--) {
            foreach (int bucket in buckets[i]) {
                if (k == 0) return result.ToArray();
                result.Add(bucket);
                k--;
            }
        }

        return result.ToArray();
    }
}
