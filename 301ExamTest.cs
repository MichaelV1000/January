using System;
using System.Text;
using System.IO;

string GetFirstCharacter(string fn)
{
    try
    {
        string[] lines = File.ReadAllLines(fn);

        StringBuilder sb = new StringBuilder();
        foreach (string line in lines)
        {
            if (line.Length > 0)
            {
                sb.Append(line[0]);
            }
        }
        return sb.ToString();
    }
    catch (Exception ex)
    {
        Console.WriteLine("Error: " + ex);
        return "";
    }
}

Console.WriteLine(GetFirstCharacter("words.txt"));