public class TimeMap {
    public Dictionary<string, List<string[]>> store;

    public TimeMap() {
        store = new();
    }
    
    public void Set(string key, string value, int timestamp) {
        if (!store.ContainsKey(key)) {
            store[key] = new List<string[]>();
        }
        store[key].Add(new string[2] { value, timestamp.ToString() });
    }
    
    public string Get(string key, int timestamp) {
        if (!store.ContainsKey(key)) return "";

        List<string[]> values = store[key];
        int l = 0;
        int r = values.Count - 1;
        string res = "";

        while (l <= r) {
            int m = (l + r) / 2;

            if (int.Parse(values[m][1]) <= timestamp) {
                l = m + 1;
                res = values[m][0];
            } else {
                r = m - 1;
            }
        }

        return res;
    }
}
