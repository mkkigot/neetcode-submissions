public class Solution {
    public int[] TwoSum(int[] nums, int target)
    {

        int[] match = new int[2];

        for (int i = 0; i < nums.Length; i++)
        {
            match[0] = i;

            for (int p = i + 1; p < nums.Length; p++)
            {
                if ((nums[i] + nums[p] == target))
                {
                    match[1] = p;
                    return match;
                }

            }
        }

        return new int[2];
    }
}
