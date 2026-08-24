public class Solution {
    public bool IsAnagram(string s, string t)
    {
        char[] s_array = s.Trim().ToArray(), 
            t_array = t.Trim().ToArray();
        
        if (s_array.Length != t_array.Length)
            return false;

        Array.Sort(s_array);
        Array.Sort(t_array);

        for(int i =0; i < s_array.Length; i++)
        {
            if (s_array[i] == t_array[i])
                continue;
            else
                return false;
        }

        return true;

    }
}
