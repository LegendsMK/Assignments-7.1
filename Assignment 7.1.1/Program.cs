//You are a student who has recently taken an exam with your classmates.
//However, the professor has not yet provided the students with a sorted list of exam scores.
//To make things easier, you write a program to sort exam scores
//in ascending order using the selection sort algorithm.
//This way, you can obtain the sorted list of scores and see how you performed compared to your classmates.
//Also, you choose selection sort since that is an easy way of implementation.

class Program
{
    static void Main(string[] args)
    {
        //Sample exam scores
        int[] examScores = { 91, 99, 69, 94, 85, 81, 82 };

        Console.WriteLine("Original Exam Scores:");
        PrintArray(examScores);

        SelectionSort(examScores);

        Console.WriteLine("\nSorted Exam Scores (Ascending):");
        PrintArray(examScores);
    }

    static void SelectionSort(int[] scores)
    {
        int n = scores.Length;

        //Move the boundary of the unsorted subarray, one at a time
        for (int i = 0; i < n - 1; i ++)
        {
            //Assuming i holds the minimum element
            int minIndex = i;

            //Search the remaining unsorted part of the aray
            for (int j = i + 1; j < n; j++)
            {
                if (scores[j] < scores[minIndex])
                {
                    //update the minimum element
                    minIndex = j;
                }
            }
            //Swap the found minimum element with the first element of the unsorted bit
            if (minIndex != i)
            {
                int temp = scores[i];
                scores[i] = scores[minIndex];
                scores[minIndex] = temp;
            }
        }
    }
    //Quick PrintArray Method
    static void PrintArray(int[] array)
    {
        Console.WriteLine(string.Join(", ", array));
    }
}