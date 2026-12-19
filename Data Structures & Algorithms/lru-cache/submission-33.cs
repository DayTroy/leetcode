public class ListNode {
    public int key;
    public int value;
    public ListNode next;
    public ListNode prev;
    
    public ListNode(int key, int value) {
        this.key = key;
        this.value = value;
        this.next = null;
        this.prev = null;
    }
}

public class LRUCache {
    public Dictionary<int, ListNode> cache;
    public ListNode start;
    public ListNode end;
    public int capacity;

    public LRUCache(int capacity) {
        this.cache = new();
        this.capacity = capacity;
        this.start = new ListNode(0, 0);
        this.end = new ListNode(0, 0);

        this.start.next = this.end;
        this.end.prev = this.start;
    }

    public void Insert(ListNode node) {
        ListNode left = this.end.prev;
        ListNode right = this.end;

        left.next = node;
        right.prev = node;

        node.prev = left;
        node.next = right;
    }

    public void Remove(ListNode node) {
        ListNode left = node.prev;
        ListNode right = node.next;

        left.next = right;
        right.prev = left;

        node.prev = null;
        node.next = null;
    }
    
    public int Get(int key) {
        if (!this.cache.ContainsKey(key)) return -1;

        ListNode node = this.cache[key];

        Remove(node);
        Insert(node);

        return node.value;
    }
    
    public void Put(int key, int value) {
        if (this.cache.ContainsKey(key)) {
            Remove(this.cache[key]);
        }

        ListNode node = new ListNode(key, value);
        this.cache[key] = node;
        Insert(node);

        if (this.cache.Count > this.capacity) {
            ListNode nodeToRemove = this.start.next;
            Remove(nodeToRemove);
            this.cache.Remove(nodeToRemove.key);
        }
    }
}
