public class Solution {
    private int maxSum = int.MinValue;

    public int MaxPathSum(TreeNode root) {
        DFS(root);
        return maxSum;
    }

    public int DFS(TreeNode node) {
        if (node == null) return 0;
        
        int leftValue = DFS(node.left);
        int rightValue = DFS(node.right);

        int leftMax = Math.Max(0, leftValue);
        int rightMax = Math.Max(0, rightValue);

        maxSum = Math.Max(maxSum, leftMax + node.val + rightMax);

        return Math.Max(node.val + leftMax, node.val + rightMax);
    }
}
