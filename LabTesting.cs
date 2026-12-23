List<char> letters = new() { 'a', 'b', 'c' };

void PrintArr<T>(List<T> arr)
{
    foreach (T i in arr)
    {
        Console.WriteLine(i);
    }
    Console.WriteLine();
}

PrintArr(letters);

letters.Insert(0, 'w');
letters.Insert(2, 'w');

PrintArr(letters);