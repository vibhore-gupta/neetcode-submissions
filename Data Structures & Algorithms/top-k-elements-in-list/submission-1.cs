public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        if (nums.Length == 0 || k == 0){
            return new int[0];
        }

        var map = new Dictionary<int, int>();

        for(var i=0;i<nums.Length;i++){
            if(map.ContainsKey(nums[i])){
                map[nums[i]] += 1;
            }
            else{
                map[nums[i]] = 1;
            }
        }
        var arr = new List<int[]>();

        foreach(var kv in map){
            arr.Add(new int[] {kv.Value, kv.Key});
        }

        arr.Sort((a, b) => a[0].CompareTo(b[0]));

        return arr.Skip(arr.Count - k).Take(k).Select(x => x[1]).ToArray();
    }
}
