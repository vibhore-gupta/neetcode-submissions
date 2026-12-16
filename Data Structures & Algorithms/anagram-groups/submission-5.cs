public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        var map = new Dictionary<string, bool>();
        for (var i=0;i<strs.Length;i++){
            map[strs[i]] = false;
        }

        var result = new List<List<string>>();
        for (var i=0;i<strs.Length;i++){
            if(map[strs[i]] == true){
                continue;
            }
            var matches = new List<string>();
            matches.Add(strs[i]);
            for(var j=i+1;j<strs.Length;j++){
                if(IsAnagram(strs[i], strs[j])){
                    map[strs[j]]= true;
                    matches.Add(strs[j]);
                }
            }
            result.Add(matches);
        }

        return result;        
    }

    private bool IsAnagram(string a , string b){
        if(a.Length != b.Length){
            return false;
        }

        var alphabets = new int[26];

        for (var i=0;i<a.Length;i++){
            alphabets[a[i] - 'a']++;
            alphabets[b[i] - 'a']--;
        }
        return alphabets.All(x => x == 0);
    }
}
