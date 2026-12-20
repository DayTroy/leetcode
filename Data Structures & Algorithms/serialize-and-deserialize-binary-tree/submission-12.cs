/**
 * Definition for a binary tree node.
 * public class TreeNode {
 *     public int val;
 *     public TreeNode left;
 *     public TreeNode right;
 *     public TreeNode(int val=0, TreeNode left=null, TreeNode right=null) {
 *         this.val = val;
 *         this.left = left;
 *         this.right = right;
 *     }
 * }
 */

public class Codec {
    public string Serialize(TreeNode root) {
        StringBuilder res = new();
        SerializeBFS(root, res);
        return res.ToString();
    }

    public void SerializeBFS(TreeNode root, StringBuilder res) {
        Queue<TreeNode> queue = new();

        queue.Enqueue(root);
        while (queue.Count > 0) {
            TreeNode node = queue.Dequeue();

            if (node == null) {
                res.Append("N#");
                continue;
            } else {
                res.Append(node.val.ToString());
                res.Append('#');
            }
            queue.Enqueue(node.left);
            queue.Enqueue(node.right);
        }
    }

    public TreeNode Deserialize(string data) {
        string[] nodes = data.Split('#');

        if (nodes[0] == "N") return null;

        return DeserializeBFS(nodes);
    }
    
    public TreeNode DeserializeBFS(string[] nodes) {
        Queue<TreeNode> queue = new();
        int i = 1;
        TreeNode root = new(int.Parse(nodes[0]));
        queue.Enqueue(root);

        while (queue.Count > 0) {
            TreeNode parent = queue.Dequeue();

            if (nodes[i] != "N") {
                TreeNode left = new(int.Parse(nodes[i]));
                parent.left = left;
                queue.Enqueue(left);
            }
            i++;
            if (nodes[i] != "N") {
                TreeNode right = new(int.Parse(nodes[i]));
                
                parent.right = right;
                queue.Enqueue(right);
            }
            i++;
        }

        return root;
    }

}
