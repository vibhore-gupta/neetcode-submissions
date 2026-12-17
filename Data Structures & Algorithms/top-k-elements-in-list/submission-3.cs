public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        if (nums.Length == 0 || k == 0){
            return new int[0];
        }

        var map = new Dictionary<int, int>();
        var freq = new List<int>[nums.Length +1];

        for (int i=0;i<freq.Length;i++){
            freq[i] = new List<int>();
        }

        for(var i=0;i<nums.Length;i++){
            if(map.ContainsKey(nums[i])){
                map[nums[i]] += 1;
            }
            else{
                map[nums[i]] = 1;
            }
        }

        foreach(var kv in map){
            freq[kv.Value].Add(kv.Key);
        }

        var result = new int[k];
        var index = 0;
        for (var i = freq.Length - 1; i > 0 && index < k; i--) {
            foreach(int n in freq[i]){
                result[index] = n;
                index++;
                if (index == k) {
                    return result;
                }
            }
        }
        return result;
    }
}
