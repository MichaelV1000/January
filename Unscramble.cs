using System;

List<string> PutWordsIntoArray(string fileName)
{
    List<string> words = new List<string>();
    using (StreamReader sr = new StreamReader(fileName))
    {
        string line;

        while ((line = sr.ReadLine()) != null)
        {
            bool realWord = true;
            int count = 0;
            foreach (char c in line)
            {
                if (!((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z')))
                {
                    realWord = false;
                }

                if (count > 0 && !(c >= 'a' && c <= 'z'))
                {
                    realWord = false;
                }
                count++;
            }

            if (realWord)
            {
                words.Add(line.ToLower());
            }
        }
    }

    return words;
}

/// <summary>
/// swaps two characters in an array
/// </summary>
/// <param name="chars"> the array of characters </param>
/// <param name="index1"> index of the first character </param>
/// <param name="index2"> index of the second character </param>
void SwapChars(char[] chars, int index1, int index2)
{
    char temp = chars[index1];
    chars[index1] = chars[index2];
    chars[index2] = temp;
}

void PrintArr<T>(T[] arr)
{
    foreach (T item in arr)
    {
        Console.Write(item);
    }
}

int GetWordScore(string word)
{
    word = word.ToLower();
    int score = 0;

    foreach (char c in word)
    {
        score += (int)c;
    }

    return score;
}

bool ArrEquals(char[] arr1, char[] arr2)
{
    bool eq = true;
    if (arr1.Length == arr2.Length)
    {
        for (int i = 0; i < arr1.Length; i++)
        {
            if (arr1[i] != arr2[i])
            {
                eq = false;
            }
        }
    }
    else
    {
        eq = false;
    }

    return eq;
}

List<string> Unscramble(List<string> dict, string scramble)
{
    List<string> matches = new();
    char[] scrambleArr = scramble.ToCharArray();
    scramble = scramble.ToLower();
    foreach (string word in dict)
    {
        if (word == scramble)
        {
            matches.Add(word);
        }
        if (word.Length == scramble.Length && GetWordScore(word) == GetWordScore(scramble))
        {
            char[] wordArr = word.ToCharArray();

            int correctIndex = 0;
            for (int i = 0; i < wordArr.Length;)
            {
                int j;
                for (j = 0; j < scrambleArr.Length; j++)
                {
                    //Console.Write("Word: ");
                    //PrintArr<char>(wordArr);
                    //Console.WriteLine();

                    //Console.Write("Scramble: ");
                    //PrintArr<char>(scrambleArr);
                    //Console.WriteLine();
                    if (scrambleArr[i] == wordArr[j])
                    {
                        PrintArr<char>(wordArr);
                        Console.WriteLine();
                        SwapChars(wordArr, i, j);
                        Console.Write("Swapped: ");
                        PrintArr<char>(wordArr);
                        Console.WriteLine();
                        break;
                    }
                }

                

                if (j == scrambleArr.Length)
                {
                    break;
                }

                if (scrambleArr[i] == wordArr[i])
                {
                    i++;
                }
            }

            if (ArrEquals(wordArr, scrambleArr))
            {
                matches.Add(word);
            }
        }
    }
    return matches;
}





List<string> dictionary = PutWordsIntoArray("dictionary.txt");


foreach (string match in Unscramble(dictionary, "shelf"))
{
    Console.WriteLine(match);
}

char[] arr1 = { 'a', 'b', 'c' };

char[] arr2 = { 'a', 'b', 'c' };

if (arr1.Equals(arr2))
{
    Console.WriteLine(true);
}
else
{
    Console.WriteLine(false);
}