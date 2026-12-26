public class Solution {
    public int MaxArea(int[] heights) {
        if(heights.Length == 0) return 0;

        var left = 0;
        var right = heights.Length - 1;

        var best = int.MinValue;

        while(left < right){
            var area = (right-left) * Math.Min(heights[left], heights[right]);
            best = Math.Max(area, best);

            if (heights[left] <= heights[right]){
                left++;
            }
            else{
                right--;
            }
        }
        return best;
    }
}
