    public interface ILeetCode
    {
        /// <summary>
        /// 349. Intersection of Two Arrays
        /// Given two integer arrays nums1 and nums2, return an array of their intersection. 
        /// Each element in the result must be unique and you may return the result in any order.
        /// </summary>
        /// <param name="nums1"></param>
        /// <param name="nums2"></param>
        /// <returns></returns>
        int[] Intersection(int[] nums1, int[] nums2);
        /// <summary>
        ///  268. Missing Number (Easy)
        /// </summary>
        /// <param name="nums"></param>
        /// <returns></returns>
        int MissingNumberExclusiveOr(int[] nums);
        /// <summary>
        /// 268. Missing Number (Easy)
        /// </summary>
        /// <param name="nums"></param>
        /// <returns></returns>
        int MissingNumber(int[] nums);
        /// <summary>
        /// 268. Missing Number Using a HashSet (Easy)
        /// </summary>
        /// <param name="nums"></param>
        /// <returns></returns>
        int MissingNumberHashSet(int[] nums);
        /// <summary>
        /// 268. Missing Number Brute Force (Easy)
        /// </summary>
        /// <param name="nums"></param>
        /// <returns></returns>
        int MissingNumberBruteForce(int[] nums);
        /// <summary>
        /// 121. Best Time to Buy and Sell Stock (Input: prices = [7,1,5,3,6,4]) Output: 5
        /// </summary>
        /// <param name="prices"></param>
        /// <returns></returns>
        public int MaxProfit(int[] prices);
        /// <summary>
        /// 11. Container With Most Water [1,8,6,2,5,4,8,3,7]
        /// </summary>
        /// <param name="height"></param>
        /// <returns></returns>
        int MaxArea(int[] height);
        /// <summary>
        /// 739. Daily Temperatures 
        /// Given an array of integers temperatures represents the daily temperatures, return an array answer such that answer[i] is the number of days
        /// you have to wait after the ith day to get a warmer temperature. If there is no future day for which this is possible, keep answer[i] == 0 instead.
        /// Example 1:
        /// Input: temperatures = [73, 74, 75, 71, 69, 72, 76, 73]
        /// Output: [1, 1, 4, 2, 1, 1, 0, 0]
        /// </summary>
        /// <param name="s"></param>
        /// <param name="t"></param>
        /// <returns></returns>
        int[] DailyTemperatures(int[] temperatures);
        /// <summary>
        /// 76. Minimum Window Substring (Hard)
        /// </summary>
        /// <param name="s"></param>
        /// <param name="t"></param>
        /// <returns></returns>
        string MinWindow(string s, string t);
        /// <summary>
        /// 242. Valid Anagram (Easy)
        /// </summary>
        /// <param name="s"></param>
        /// <param name="t"></param>
        /// <returns></returns>
        bool IsAnagram(string s, string t);
        /// <summary>
        /// 242. Valid Anagram Unicode (Easy)
        /// // s, t consist of lowercase English letters
        /// </summary>
        /// <param name="s"></param>
        /// <param name="t"></param>
        /// <returns></returns>
        bool IsAnagramUnicode(string s, string t);
        /// <summary>
        /// 20. Valid Parentheses (Easy)
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
        bool IsValid(string s);
        /// <summary>
        /// 1. Two Sum
        /// </summary>
        /// <param name="nums"></param>
        /// <param name="target"></param>
        /// <returns></returns>
        int[] TwoSum(int[] nums, int target);
        /// <summary>
        /// 125. Valid Palindrome
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
        bool IsPalindrome(string s);
        /// <summary>
        /// 125. Valid Palindrome (Two Pointers)
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
        bool IsPalindromeReverseString(string s);
        /// <summary>
        /// 42. Trapping Rain Water (Hard)
        /// Input: height = [0,1,0,2,1,0,1,3,2,1,2,1]
        /// Output: 6
        /// </summary>
        /// <param name="height"></param>
        /// <returns></returns>
        int Trap(int[] height);
        /// <summary>
        /// 28. Find the Index of the First Occurrence in a String (needle / haystack) interview ready naive approach
        /// </summary>
        /// <param name="haystack"></param>
        /// <param name="needle"></param>
        /// <returns></returns>
        int StrStr(string haystack, string needle);
        /// <summary>
        /// 28. Find the Index of the First Occurrence in a String (needle / haystack) brute force but still valid 
        /// </summary>
        /// <param name="haystack"></param>
        /// <param name="needle"></param>
        /// <returns></returns>
        int StrStrNaiveSubstringApproach(string haystack, string needle);
        /// <summary>
        /// 59. Spiral Matrix II (Medium) Given a positive integer n, generate an n x n matrix filled with elements from 1 to n2 in spiral order. Input: n = 3  Output: [[1,2,3],[8,9,4],[7,6,5]]
        /// </summary>
        /// <param name="n"></param>
        /// <returns></returns>
        int[][] GenerateMatrix(int n);
        /// <summary>
        /// 70. Climbing Stairs 
        /// </summary>
        /// <param name="n"></param>
        /// <returns></returns>
        int ClimbStairs(int n);
        /// <summary>
        /// 704. Binary Search (Easy)
        /// </summary>
        /// <param name="nums"></param>
        /// <param name="target"></param>
        /// <returns></returns>
        int Search(int[] nums, int target);
    }
