public class Solution {
    public int[] MaxSlidingWindow(int[] nums, int k) {
        List<int> result = new();
        List<int> deck = new();

        int l = 0;
        int r = 0;
        while (r < nums.Length) {
            while (deck.Count > 0 && nums[deck[deck.Count - 1]] < nums[r]) {
                deck.RemoveAt(deck.Count - 1);
            }
            deck.Add(r);

            if (l > deck[0]) {
                deck.RemoveAt(0);
            }

            if (r - l + 1 == k) {
                result.Add(nums[deck[0]]);
                l++;
            }
            r++;
        }

        return result.ToArray();
    }
}