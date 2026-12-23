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
                words.Add(line);   
            }
        }
    }

    return words;
}

List<string> dictionary = PutWordsIntoArray("dictionary.txt");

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

List<string> Unscramble(List<string> dict, string scramble)
{
    List<string> matches = new();
    char[] scrambleArr = scramble.ToCharArray();
    foreach (string word in dict)
    {
        if (word == scramble)
        {
            matches.Add(word);
        }
        if (word.Length == scramble.Length)
        {
            char[] wordArr = word.ToCharArray();
            
            for (int i = 0; i < wordArr.Length; i++)
            {
                for (int j = 0; j < scrambleArr.Length; j++)
                {
                    
                }
            }
        }
    }
    return null;
}