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

        var heap = new PriorityQueue<int, int>();
        foreach(var kv in map){
            heap.Enqueue(kv.Key, kv.Value);

            if(heap.Count > k){
                heap.Dequeue();
            }
        }

        var result = new int[k];

        for (var i=0;i<k;i++){
            result[i] = heap.Dequeue();
        }
        return result;
    }
}
