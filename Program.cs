
// int SumArray(int[] numbers)
// {
//     int sum = numbers[0];

//     foreach (int number in numbers)
//     {
//         sum += number;
//     }

//     return sum;
// }
// Console.WriteLine(SumArray(new int[] { 5, -5, 5 }));
// int[] scores = { 60, 80, 40, 80, 90 };
// int CountAtLeast(int[] numbers, int limit)
// {
//     int count = 0;

//     foreach (int number in numbers)
//     {
//         if (number >= limit)
//         {
//             count++;
//         }
//     }

//     return count;
// }
// Console.WriteLine(CountAtLeast(scores, 50));


// int CountAtLeast(int[] numbers, int limit)
// {
//     int count = 0;

//     foreach (int number in numbers)
//     {
//         if (number >= limit)
//         {
//             count++;
//         }
//     }

//     return count;
// }
// Console.WriteLine(CountAtLeast(new int[] { 40, 50, 80 }, 50));

// int[] scores = { 60, 80, 40, 80, 90 };
// int FindMax(int[] numbers)
// {
//     int max = numbers[0];

//     for (int i = 1; i < numbers.Length; i++)
//     {
//         if (numbers[i] > max)
//         {
//             max = numbers[i];
//         }
//     }

//     return max;
// }
// int FindMin(int[] numbers)
// {
//     int min = numbers[0];

//     for (int i = 1; i < numbers.Length; i++)
//     {
//         if (numbers[i] < min)
//         {
//             min = numbers[i];
//         }
//     }

//     return min;
// }
// Console.WriteLine($":максимальная {FindMax(scores)}");
// Console.WriteLine($":максимальная {FindMin(scores)}");

// int FindMin(int[] numbers) !!!!!!!!!!!!!!!!!!!!!!!!!!
// {
//     int min = numbers[0];
//     for (int i = 1; i < numbers.Length; i++)
//      {
//          if (numbers[i] < min)
//        {
//             min = numbers[i];
//          }
//      }

//     return min;
// }
// Console.WriteLine(FindMin(new int[] { 12, 4, 9 }, 4));

int[] scores = { 60, 80, 40, 80, 90 };
int FindIndex(int[] numbers, int target)
{
    for (int i = 0; i < numbers.Length; i++)
    {
        if (numbers[i] == target)
        {
            return i;
        }
    }

    return -1;
}
Console.WriteLine(FindIndex(scores, 80));
Console.WriteLine(FindIndex(scores, 100));