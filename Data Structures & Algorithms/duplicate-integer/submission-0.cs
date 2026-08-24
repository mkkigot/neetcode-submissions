public class Solution {
    public bool hasDuplicate(int[] nums) {
        HashSet<int> hashn = new HashSet<int>();
        foreach(int n in nums)
        {
            if(hashn.Contains(n))
                return true;
            else 
                hashn.Add(n);
        }
        return false;
    }
}