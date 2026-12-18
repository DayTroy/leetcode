/*
// Definition for a Node.
public class Node {
    public int val;
    public Node next;
    public Node random;
    
    public Node(int _val) {
        val = _val;
        next = null;
        random = null;
    }
}
*/

public class Solution {
    public Node copyRandomList(Node head) {
        if (head == null) return null;
        Dictionary<Node, Node> oldToNew = new();
        // oldToNew[null] = null;

        Node curr = head;
        while (curr != null) {
            oldToNew[curr] = new Node(curr.val);
            curr = curr.next;
        }

        curr = head;
        while (curr != null) {
            Node clone = oldToNew[curr];
            
            if (curr.next == null) {
                clone.next = null;
            } else {
                clone.next = oldToNew[curr.next];
            }

            if (curr.random == null) {
                clone.random = null;
            } else {
                clone.random = oldToNew[curr.random];
            }
            
            // clone.random = oldToNew[curr.random];
            curr = curr.next;
        }

        return oldToNew[head];
    }
}
