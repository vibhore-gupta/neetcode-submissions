public class Solution {
    public int MaxPoints(int[][] points) {
        if(points.Length <= 2){
            return points.Length;
        }

        var res = int.MinValue;

        for (var i=0;i< points.Length;i++){
            var cached = new Dictionary<double, int>();
            for(var j=i+1;j<points.Length;j++){
                var slope = GetSlope(points[i], points[j]);
                if (slope == -0.0) slope = 0.0;
                if (!cached.TryGetValue(slope, out int count)){
                    cached[slope] = 1;
                }
                else{
                    cached[slope] += 1;
                }
                res = Math.Max(res, cached[slope] + 1);
            }
        }

        return res;
    }

    private double GetSlope(int[] p1, int[] p2){
        if (p1[0] == p2[0]) return double.PositiveInfinity;
        return (double)(p2[1] - p1[1]) / (p2[0] - p1[0]);
    }
}
