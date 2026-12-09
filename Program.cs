using System;

// --- ТВОИ МЕТОДЫ ИЗ ЗАКОММЕНТИРОВАННОГО КОДА ---

// 1. Сумма (исправлено: sum = 0, а не sum = numbers[0])
int SumArray(int[] numbers)
{
    int sum = 0;
    foreach (int number in numbers)
    {
        sum += number;
    }
    return sum;
}

// 2. Подсчет 50+ (все правильно)
int CountAtLeast(int[] numbers, int limit)
{
    int count = 0;
    foreach (int number in numbers)
    {
        if (number >= limit)
        {
            count++;
        }
    }
    return count;
}

// 3. Максимум (все правильно)
int FindMax(int[] numbers)
{
    int max = numbers[0];
    for (int i = 1; i < numbers.Length; i++)
    {
        if (numbers[i] > max)
        {
            max = numbers[i];
        }
    }
    return max;
}

// 4. Минимум (исправлено: min = numbers[0], а не 0)
int FindMin(int[] numbers)
{
    int min = numbers[0];
    for (int i = 1; i < numbers.Length; i++)
    {
        if (numbers[i] < min)
        {
            min = numbers[i];
        }
    }
    return min;
}

// 5. Поиск индекса (исправлено: сразу return i, чтобы найти первое совпадение)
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

// Вариант 2 
int CountValue(int[] numbers, int target)
{
    int count = 0;
    foreach (int number in numbers)
    {
        if (number == target)
        {
            count++;
        }
    }
    return count;
}

//ШАГ 7 ОСНОВНАЯ ПРОГРАММА 

int[] scores = new int[7];

Console.WriteLine("Введите 7 результатов:");
for (int i = 0; i < scores.Length; i++)
{
    Console.Write($"Результат {i + 1}: ");
    scores[i] = Convert.ToInt32(Console.ReadLine());
}

Console.WriteLine("\n>>> Анализ результатов <<<");
Console.WriteLine($"Сумма: {SumArray(scores)}");
Console.WriteLine($"Минимум: {FindMin(scores)}");
Console.WriteLine($"Максимум: {FindMax(scores)}");
Console.WriteLine($"Результатов 50 и больше: {CountAtLeast(scores, 50)}");

Console.Write("\nКакой результат найти: ");
int target = Convert.ToInt32(Console.ReadLine());
int index = FindIndex(scores, target);

if (index == -1)
{
    Console.WriteLine("Результат не найден");
}
else
{
    Console.WriteLine($"Первый индекс: {index}");
}
Console.WriteLine($"\nКоличество вхождений числа {target}: {CountValue(scores, target)}");