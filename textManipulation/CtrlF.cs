void FindWord(string input, string word)
{
    using (StreamReader sr = new StreamReader(input))
    {
        string line;

		while ((line = sr.ReadLine()) != null)
        {
            bool eq = true;
            foreach (char c in line)
            {
                for (int i = 0; i < word.Length;)
                {
                    // char == char in word
                    if (c.Equals(word[i]))
                    {
                        i++;
                        eq = true;
                    }
                    // char != char in word
                    else
                    {
                        i = 0;
                        eq = false;
                    }
                }
            }
        }
    }
}