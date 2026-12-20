public class Solution {
    int MaxPath = int.MinValue;
    public int MaxPathSum(TreeNode root) {
        DFS(root);
        return MaxPath;
    }

    public int DFS(TreeNode node) {
        if (node == null) return 0;

        int left = DFS(node.left);
        int right = DFS(node.right);

        left = left > 0 ? left : 0;
        right = right > 0 ? right : 0;

        MaxPath = Math.Max(MaxPath, left + right + node.val);

        return node.val + Math.Max(left, right);
    }
}