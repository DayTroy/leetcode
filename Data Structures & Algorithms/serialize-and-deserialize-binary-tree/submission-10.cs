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

        SerializeDFS(root, res);

        return res.ToString();
    }

    public void SerializeDFS(TreeNode node, StringBuilder res) {
        if (node == null) {
            res.Append("N#");
            return;
        }

        res.Append(node.val.ToString());
        res.Append('#');

        SerializeDFS(node.left, res);
        SerializeDFS(node.right, res);
    }

    public TreeNode Deserialize(string data) {
        string[] nodes = data.Split('#');
        int i = 0;

        return DeserializeDFS(nodes, ref i);
        
    }
    
    public TreeNode DeserializeDFS(string[] data, ref int i) {
        if (data[i] == "N") {
            i++;
            return null;
        }

        TreeNode node = new(int.Parse(data[i]));
        i++;
        node.left = DeserializeDFS(data, ref i);
        node.right = DeserializeDFS(data, ref i);
        return node;
    }

}
