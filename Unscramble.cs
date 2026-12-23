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

List<string> Unscramble(List<string> dict, string scramble)
{
    List<string> matches = new();
    char[] scrambleArr = scr
    foreach (string word in dict)
    {
        if (word == scramble)
        {
            matches.Add(word);
        }
        if (word.Length == scramble.Length)
        {
            char[] wordArr = word.ToCharArray();

        }
    }
    Console.WriteLine();
    return null;
}