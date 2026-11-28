public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        Dictionary<int,int> dict= new Dictionary<int,int>();
        int[] result=new int[2];

        for(int i=0;i<nums.Length;i++)
        {
            if(!dict.ContainsKey(nums[i]))
            {
                dict.Add(nums[i],i);
            }
            else
            {
                dict[nums[i]]=i;
            }
        }

        for(int i=0;i<nums.Length;i++)
        {
            int lookup=target-nums[i];
            if(dict.ContainsKey(lookup) && dict[lookup]!=i)
            {
                result[0]=i;
                result[1]=dict[lookup];
                return result;
            }
        }
        return [-1,-1];

    }
}
