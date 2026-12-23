void WriteFile(string input, string output, int screenWidth)
{
	List<string> lines = new();

	using (FileStream fs = File.Create(output))
	{
	
	}

	using (StreamReader sr = new StreamReader(input))
	{
		string line;

		while ((line = sr.ReadLine()) != null)
		{
			while (line.Length > screenWidth)
			{
				// case #1: there's a space at the end
				if (line[screenWidth].Equals(" "[0]))
				{
					lines.Add(line.Substring(0, screenWidth));
					line = line.Substring(screenWidth);
				}
				else
				{
					int cur = screenWidth;
					while (!line[cur].Equals(" "[0]))
					{
						cur--;
					}
					lines.Add(line.Substring(0, cur));
					line = line.Substring(cur);
				}

			}

			if (line.Length > 0)
			{
				lines.Add(line);
			}
		}
	}
	
	using (StreamWriter outputFile = new StreamWriter(output))
        {
            foreach (string line in lines)
                outputFile.WriteLine(line);
        }
}


WriteFile("BMovie.txt", "output.txt", 300);