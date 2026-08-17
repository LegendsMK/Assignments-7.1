//You are given two strings word1 and word2.
//Merge the strings by adding letters in alternating order, starting with word1.
//If a string is longer than the other, append the additional letters onto the end of the merged string.
//Return the merged string.

using System;
using System.Diagnostics.CodeAnalysis;
public class Solution
{
    public string MergeAlternately(string word1, string word2)
    {
        //Identify length of each "word"
        int length1 = word1.Length;
        int length2 = word2.Length;

        //Create a fixed-size character array for the exact total length of both "words" combined
        char[] mergedArray = new char[length1 + length2];

        //Create a tracking variable initilized at slot 0 and where we'll write the next character
        int writeIndex = 0;

        //Determine longer strong, set it to max amount of loops
        int maxIndex;
        if (length1 > length2)
        {
            maxIndex = length1;
        }
        else
        {
            maxIndex = length2;
        }

        //Loop up to the length of the longer string
         for (int i = 0; i < maxIndex; i++)
        {
            //If it still exists, write a character from the word1 first, if it doesn't exist, skip to next step
            if (i < length1)
            {
                mergedArray[writeIndex] = word1[i];
                writeIndex++;
            }
            //If it still exists, then write a character from word2
            if (i < length2)
            {
                mergedArray[writeIndex] = word2[i];
                writeIndex++;
            }
        }

        //Convert the char array back to a string
        return new string(mergedArray);
    }
}

//Test
public class Program
{
    public static void Main(string[] args)
    {
        Solution solution = new();

        //Test Case 1
        string word1example1 = "abc";
        string word2example1 = "xyz";
        string expected1 = "axbycz";
        string result1 = solution.MergeAlternately(word1example1, word2example1);

        PrintTestResult(1, word1example1, word2example1, expected1, result1);

        //Test Case 2
        string word1example2 = "ab";
        string word2example2 = "wxyz";
        string expected2 = "awbxyz";
        string result2 = solution.MergeAlternately(word1example2, word2example2);

        PrintTestResult(2,  word1example2, word2example2, expected2, result2);

        //Test Case 3
        string word1example3 = "abcd";
        string word2example3 = "yz";
        string expected3 = "aybzcd";
        string result3 = solution.MergeAlternately(word1example3, word2example3);

        PrintTestResult(3,  word1example3, word2example3, expected3, result3);
    }
    //Print Results method because I'm lazy
    private static void PrintTestResult(int testNum, string w1, string w2, string ex, string re)
    {
        bool isSuccess = ex == re;

        Console.WriteLine($"   Test Case {testNum}   ");
        Console.WriteLine($"Inputs:  word1 = \"{w1}\", word2 = \"{w2}\"");
        Console.WriteLine($"Expected: \"{ex}\"");
        Console.WriteLine($"Result: \"{re}\"");
        Console.WriteLine($"Completed:  {(isSuccess ? "Passed" : "Failed")}");
        Console.WriteLine();
    }
}
